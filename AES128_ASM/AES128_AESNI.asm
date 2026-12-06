; ============================================================================
; Project:       AES-128 File Encryption
; Course:        Języki Asemblerowe
;
; Author:        kw316202
; Semester:      5
; Academic Year: 2026/2027
; Date:          04.12.2026
; Version:       1.0.0
;
; Description:
; Implementation of AES-128 in CTR (Counter Mode) using x64 assembly.
; AES-128 encrypts 128-bit blocks using a 128-bit key and 10 rounds.
;
; File description:
; Hardware-accelerated AES-128 encryption using AESENC and AESENCLAST.
; CTR mode generates a keystream by encrypting successive counter blocks
; and XORs it with the input data. The same procedure encrypts and decrypts.
; The counter block consists of a 96-bit nonce and a 32-bit counter.
; Full data blocks use SIMD XOR; partial blocks use byte-wise XOR.

; AES parameters (assembly-time constants).
AES_BLOCK_SIZE EQU 16 ; State and round key size in bytes (128 bits).
AES_ROUNDS EQU 10 ; Number of AES-128 encryption rounds.
ROUND_KEYS_SIZE EQU 176 ; Size of 11 expanded round keys in bytes.

.code

; Public symbols available to other object files.
PUBLIC ASM_AESNI_Cipher
PUBLIC ASM_AESNI_CryptCTR

; ---------------------------------------------------------------------------
; ASM_AESNI_Cipher - Encrypt a single AES-128 block using AES-NI.
;
; Input:
;   RCX = Valid pointer to a writable 16-byte State (each byte 00h-FFh).
;   RDX = Valid pointer to 176 readable bytes containing 11 expanded
;         AES-128 round keys (each key is 16 bytes, indices 0-10).
;   State and round key buffers must not overlap.
;   CPU must support AES-NI instructions.
;
; Output:
;   [RCX] = Encrypted State, modified in-place (16 bytes, each 00h-FFh).
;   No return value (void). Round keys remain unchanged.
;
; Modified registers:
;   RDX  = Round key pointer, advanced to RoundKey[10] (base + 160).
;   R8   = Standard round counter (9 down to 0; R8D writes clear upper bits).
;   XMM0 = AES State, then encrypted State.
;   XMM1 = Current round key, finally RoundKey[10].
;   RCX is preserved. No nonvolatile registers are modified.
;
; Modified flags:
;   CF, PF, AF, ZF, SF, OF (ADD and DEC).
;   DEC does not change CF; AESENC, AESENCLAST and PXOR do not change RFLAGS.
; ---------------------------------------------------------------------------
ASM_AESNI_Cipher PROC

    ; RCX - state
    ; RDX - roundKeys

    ; Load AES state
    movdqu xmm0, xmmword ptr [rcx]

    ; Initial AddRoundKey
    movdqu xmm1, xmmword ptr [rdx]
    pxor xmm0, xmm1

    ; Move to the first round key
    add rdx, AES_BLOCK_SIZE

    ; Execute 9 standard AES rounds
    mov r8d, AES_ROUNDS - 1

AES_Round_Loop:

    movdqu xmm1, xmmword ptr [rdx] ; load round key

    aesenc xmm0, xmm1 ; execute full round with aesenc

    add rdx, AES_BLOCK_SIZE ; increment to next round key for next round

    dec r8d
    jnz AES_Round_Loop

    ; Execute final AES round
    movdqu xmm1, xmmword ptr [rdx] ; load final round key

    aesenclast xmm0, xmm1 ; perform last round aes enc

    ; Store encrypted state
    movdqu xmmword ptr [rcx], xmm0

    ret

ASM_AESNI_Cipher ENDP

; ---------------------------------------------------------------------------
; ASM_AESNI_CryptCTR stack frame layout (after SUB RSP, 104).
; RSP +   0-31  = Shadow space for nested calls (32 bytes).
; RSP +  32-39  = Data pointer (8 bytes).
; RSP +  40-47  = Data size in bytes (8 bytes).
; RSP +  48-55  = Expanded round keys pointer (8 bytes).
; RSP +  56-63  = Current data offset (8 bytes).
; RSP +  64-79  = Local counter block (16 bytes).
; RSP +  80-95  = Local keystream block (16 bytes).
; RSP +  96-103 = Alignment padding (8 bytes).
; RSP + 104-111 = Return address (not part of the allocated frame).
;
; EQU creates symbolic memory operands; it does not allocate storage.
; ---------------------------------------------------------------------------
CTR_DATA_PTR      EQU QWORD PTR [rsp + 32]
CTR_DATA_SIZE     EQU QWORD PTR [rsp + 40]
CTR_KEYS_PTR      EQU QWORD PTR [rsp + 48]
CTR_OFFSET        EQU QWORD PTR [rsp + 56]

CTR_COUNTER       EQU [rsp + 64]
CTR_KEYSTREAM     EQU [rsp + 80]
CTR_KEYSTREAM_BYTE EQU BYTE PTR [rsp + r10 + 80]

; Last four bytes of CTR_COUNTER: 32-bit unsigned big-endian counter.
; Each byte ranges from 00h to FFh. Nonce bytes 0-11 are never incremented.
CTR_COUNT_B0      EQU BYTE PTR [rsp + 76]
CTR_COUNT_B1      EQU BYTE PTR [rsp + 77]
CTR_COUNT_B2      EQU BYTE PTR [rsp + 78]
CTR_COUNT_B3      EQU BYTE PTR [rsp + 79]

; ---------------------------------------------------------------------------
; ASM_AESNI_CryptCTR - Encrypt or decrypt a data buffer using AES-128-CTR.
;
; Input (Windows x64 calling convention):
;   RCX = Valid pointer to a writable data buffer of RDX bytes.
;   RDX = Unsigned data size in bytes (0 to the available buffer size).
;   R8  = Valid pointer to 176 readable bytes of expanded AES-128 round keys.
;   R9  = Valid pointer to a readable 16-byte initial counter block:
;         bytes 0-11: nonce (96 bits), bytes 12-15: big-endian counter C
;         (0 to 2^32-1). Counter blocks must never repeat under the same key.
;   CPU must support AES-NI
;
; Output:
;   Original data buffer modified in-place (RDX input bytes, each 00h-FFh).
;   Encryption and decryption use the same XOR operation.
;   No return value (void). Input round keys and initial counter unchanged.
;   CTR provides confidentiality only; no authentication tag is generated.
;
; Modified registers (including the nested ASM_AESNI_Cipher call):
;   RAX  = Current offset, or AL = keystream byte for partial blocks.
;   RCX  = Pointer to the local keystream block during block encryption.
;   RDX  = Round key pointer during encryption, then current data pointer.
;   R8   = Standard AES round counter, overwritten by ASM_AESNI_Cipher.
;   R10  = Partial-block byte index (0 to number of bytes processed).
;   R11  = Remaining byte count, then current block size (1-16).
;   XMM0 = Counter, AES State, or data XOR result.
;   XMM1 = AES round key used by ASM_AESNI_Cipher.
;   RSP is temporarily adjusted and restored before RET.
;   R9 and all nonvolatile registers are preserved.
;
; Modified flags:
;   CF, PF, AF, ZF, SF, OF (arithmetic, comparisons and scalar XOR).
; ---------------------------------------------------------------------------
ASM_AESNI_CryptCTR PROC FRAME

    ; RCX = data pointer
    ; RDX = data size in bytes
    ; R8  = expanded round keys pointer (176 bytes)
    ; R9  = initial counter pointer (16 bytes)

    ; Reserve shadow space and local storage
    sub rsp, 104
    .allocstack 104
    .endprolog

    ; Save arguments
    mov CTR_DATA_PTR, rcx
    mov CTR_DATA_SIZE, rdx
    mov CTR_KEYS_PTR, r8

    ; Start at byte offset 0
    mov CTR_OFFSET, 0

    ; Copy initial counter
    movdqu xmm0, xmmword ptr [r9]
    movdqu xmmword ptr CTR_COUNTER, xmm0

ctr_loop:

    ; Check if all data has been processed
    mov rax, CTR_OFFSET
    cmp rax, CTR_DATA_SIZE
    jae ctr_done

    ; Copy counter to keystream buffer
    movdqu xmm0, xmmword ptr CTR_COUNTER
    movdqu xmmword ptr CTR_KEYSTREAM, xmm0

    ; Encrypt counter to generate keystream
    lea rcx, CTR_KEYSTREAM
    mov rdx, CTR_KEYS_PTR
    call ASM_AESNI_Cipher

    ; Calculate bytes remaining
    mov r11, CTR_DATA_SIZE
    sub r11, CTR_OFFSET

    ; Process at most 16 bytes
    cmp r11, 16
    jbe ctr_size_ready
    mov r11, 16

ctr_size_ready:

    ; Get pointer to current data block
    mov rdx, CTR_DATA_PTR
    add rdx, CTR_OFFSET

    ; If we have full 16 bytes block we use SIMD XOR all 16 bytes at once

    cmp r11, 16
    jne ctr_partial_block

    ; Load 16 bytes of data
    movdqu xmm0, xmmword ptr [rdx]

    ; XOR data with 16 byte keystream
    pxor xmm0, xmmword ptr CTR_KEYSTREAM

    ; Store result in-place
    movdqu xmmword ptr [rdx], xmm0

    jmp ctr_block_done

    ; If block isnt exactly 16 bytes we use scalar version of xor

ctr_partial_block:

    xor r10d, r10d

ctr_partial_loop:

    ; data[offset + i] ^= keystream[i]
    mov al, CTR_KEYSTREAM_BYTE
    xor byte ptr [rdx + r10], al

    inc r10
    cmp r10, r11
    jb ctr_partial_loop

ctr_block_done:

    ; Advance offset
    add CTR_OFFSET, r11

    ; Stop if all data has been processed
    mov rax, CTR_OFFSET
    cmp rax, CTR_DATA_SIZE
    jae ctr_done

    ; Increment counter

    inc CTR_COUNT_B3
    jnz ctr_loop

    inc CTR_COUNT_B2
    jnz ctr_loop

    inc CTR_COUNT_B1
    jnz ctr_loop

    inc CTR_COUNT_B0
    jmp ctr_loop

ctr_done:

    add rsp, 104
    ret

ASM_AESNI_CryptCTR ENDP

END