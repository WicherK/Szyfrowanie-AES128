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
; AES-128 symmetric block cipher using a 128-bit key, 128-bit blocks and 10 encryption rounds.
; CTR mode has been also implemented
;
; File description:
; Windows x64 MASM implementation of AES-128 block encryption and CTR
; processing. Uses SSE2/SSSE3 SIMD instructions for AddRoundKey, ShiftRows,
; MixColumns
; Expanded round keys are supplied by the caller.
.const

; GF(2^8) reduction constant for all 16 bytes.
ALIGN 16
ReductionMask BYTE 16 DUP(1Bh)

; Rotate bytes within each AES column by one position.
ALIGN 16
RotateColumn1 BYTE 01h, 02h, 03h, 00h ; Column 1
              BYTE 05h, 06h, 07h, 04h ; Column 2
              BYTE 09h, 0Ah, 0Bh, 08h ; Column 3
              BYTE 0Dh, 0Eh, 0Fh, 0Ch ; Column 4

; Rotate bytes within each AES column by two positions.
ALIGN 16
RotateColumn2 BYTE 02h, 03h, 00h, 01h ; Column 1
              BYTE 06h, 07h, 04h, 05h ; Column 2
              BYTE 0Ah, 0Bh, 08h, 09h ; Column 3
              BYTE 0Eh, 0Fh, 0Ch, 0Dh ; Column 4

; Rotate bytes within each AES column by three positions.
ALIGN 16
RotateColumn3 BYTE 03h, 00h, 01h, 02h ; Column 1
              BYTE 07h, 04h, 05h, 06h ; Column 2
              BYTE 0Bh, 08h, 09h, 0Ah ; Column 3
              BYTE 0Fh, 0Ch, 0Dh, 0Eh ; Column 4

S_BOX BYTE 063h, 07Ch, 077h, 07Bh, 0F2h, 06Bh, 06Fh, 0C5h
      BYTE 030h, 001h, 067h, 02Bh, 0FEh, 0D7h, 0ABh, 076h
      BYTE 0CAh, 082h, 0C9h, 07Dh, 0FAh, 059h, 047h, 0F0h
      BYTE 0ADh, 0D4h, 0A2h, 0AFh, 09Ch, 0A4h, 072h, 0C0h
      BYTE 0B7h, 0FDh, 093h, 026h, 036h, 03Fh, 0F7h, 0CCh
      BYTE 034h, 0A5h, 0E5h, 0F1h, 071h, 0D8h, 031h, 015h
      BYTE 004h, 0C7h, 023h, 0C3h, 018h, 096h, 005h, 09Ah
      BYTE 007h, 012h, 080h, 0E2h, 0EBh, 027h, 0B2h, 075h
      BYTE 009h, 083h, 02Ch, 01Ah, 01Bh, 06Eh, 05Ah, 0A0h
      BYTE 052h, 03Bh, 0D6h, 0B3h, 029h, 0E3h, 02Fh, 084h
      BYTE 053h, 0D1h, 000h, 0EDh, 020h, 0FCh, 0B1h, 05Bh
      BYTE 06Ah, 0CBh, 0BEh, 039h, 04Ah, 04Ch, 058h, 0CFh
      BYTE 0D0h, 0EFh, 0AAh, 0FBh, 043h, 04Dh, 033h, 085h
      BYTE 045h, 0F9h, 002h, 07Fh, 050h, 03Ch, 09Fh, 0A8h
      BYTE 051h, 0A3h, 040h, 08Fh, 092h, 09Dh, 038h, 0F5h
      BYTE 0BCh, 0B6h, 0DAh, 021h, 010h, 0FFh, 0F3h, 0D2h
      BYTE 0CDh, 00Ch, 013h, 0ECh, 05Fh, 097h, 044h, 017h
      BYTE 0C4h, 0A7h, 07Eh, 03Dh, 064h, 05Dh, 019h, 073h
      BYTE 060h, 081h, 04Fh, 0DCh, 022h, 02Ah, 090h, 088h
      BYTE 046h, 0EEh, 0B8h, 014h, 0DEh, 05Eh, 00Bh, 0DBh
      BYTE 0E0h, 032h, 03Ah, 00Ah, 049h, 006h, 024h, 05Ch
      BYTE 0C2h, 0D3h, 0ACh, 062h, 091h, 095h, 0E4h, 079h
      BYTE 0E7h, 0C8h, 037h, 06Dh, 08Dh, 0D5h, 04Eh, 0A9h
      BYTE 06Ch, 056h, 0F4h, 0EAh, 065h, 07Ah, 0AEh, 008h
      BYTE 0BAh, 078h, 025h, 02Eh, 01Ch, 0A6h, 0B4h, 0C6h
      BYTE 0E8h, 0DDh, 074h, 01Fh, 04Bh, 0BDh, 08Bh, 08Ah
      BYTE 070h, 03Eh, 0B5h, 066h, 048h, 003h, 0F6h, 00Eh
      BYTE 061h, 035h, 057h, 0B9h, 086h, 0C1h, 01Dh, 09Eh
      BYTE 0E1h, 0F8h, 098h, 011h, 069h, 0D9h, 08Eh, 094h
      BYTE 09Bh, 01Eh, 087h, 0E9h, 0CEh, 055h, 028h, 0DFh
      BYTE 08Ch, 0A1h, 089h, 00Dh, 0BFh, 0E6h, 042h, 068h
      BYTE 041h, 099h, 02Dh, 00Fh, 0B0h, 054h, 0BBh, 016h

;   0   4   8   12
;   1   5   9   13
;   2   6   10  14
;   3   7   11  15

;   0   4   8   12
;   5   9   13  1
;   10  14  2   6
;   15  3   7   11
ShiftRowsMask BYTE 00h, 05h, 0Ah, 0Fh ; Column 1
              BYTE 04h, 09h, 0Eh, 03h ; Column 2
              BYTE 08h, 0Dh, 02h, 07h ; Column 3
              BYTE 0Ch, 01h, 06h, 0Bh ; Column 4

.code

PUBLIC ASM_Cipher
PUBLIC ASM_CryptCTR

; ---------------------------------------------------------------------------
; ASM_AddRoundKey - XOR a State with one 128-bit round key.
;
; Input:
;   RCX = valid pointer to a writable 16-byte State (bytes 00h-FFh).
;   RDX = valid pointer to a readable 16-byte round key (bytes 00h-FFh).
;
; Output:
;   [RCX] = 16-byte State XOR round key, in-place (bytes 00h-FFh).
;   Round key unchanged; no return value.
;
; Modified registers:
;   XMM0 = State / XOR result.
;   XMM1 = loaded round key.
;   RCX and RDX are preserved.
;
; Modified flags:
;   None
; ---------------------------------------------------------------------------
ASM_AddRoundKey PROC

    ; RCX = state pointer
    ; RDX = round key pointer

    ; Load 128-bit state
    movdqu xmm0, xmmword ptr [rcx]

    ; Load 128-bit round key
    movdqu xmm1, xmmword ptr [rdx]

    ; XOR state with round key
    pxor xmm0, xmm1

    ; Write result back to state
    movdqu xmmword ptr [rcx], xmm0

    ret

ASM_AddRoundKey ENDP

; ---------------------------------------------------------------------------
; ASM_SubBytes - Substitute all 16 State bytes using the AES S-Box.
;
; Input:
;   RCX = valid pointer to a writable 16-byte State (bytes 00h-FFh).
;
; Output:
;   [RCX] = substituted State, in-place (16 bytes, each 00h-FFh).
;   No return value.
;
; Modified registers:
;   RDX = address of S_BOX (scratch register, not an input).
;   RAX = zero-extended byte index, then AL = substituted byte.
;   RCX is preserved.
;
; Modified flags:
;   None (LEA, MOVZX and MOV do not modify RFLAGS).
;
; REPT and i are assembly-time constructs, not runtime operations.
; ---------------------------------------------------------------------------
ASM_SubBytes PROC

    ; RCX = pointer to AES State (16 bytes)
    ; RDX = pointer to S-Box lookup table

    lea rdx, S_BOX

    ; Compile-time byte index
    i = 0

    ; Unroll the loop for all 16 State bytes.
    ; REPT generates instructions at assembly time,
    ; eliminating runtime loop overhead (INC, CMP, JB).
    REPT 16

        ; Load State[i] and zero-extend it to EAX.
        movzx eax, byte ptr [rcx + i]

        ; Look up the corresponding byte in S-Box.
        mov al, byte ptr [rdx + rax]

        ; Replace State[i] with the substituted byte.
        mov byte ptr [rcx + i], al

        ; Increment the compile-time index.
        i = i + 1

    ENDM

    ret

ASM_SubBytes ENDP

; ---------------------------------------------------------------------------
; ASM_ShiftRows - Cyclically shift State rows using PSHUFB.
;
; Input:
;   RCX = valid pointer to a writable 16-byte State (bytes 00h-FFh).
;
; Output:
;   [RCX] = permuted State, in-place (16 bytes, each 00h-FFh).
;   No return value.
;
; Modified registers:
;   XMM0 = State / permuted result.
;   XMM1 = ShiftRowsMask.
;   RCX is preserved.
;
; Modified flags:
;   None
; ---------------------------------------------------------------------------
ASM_ShiftRows PROC

    ; RCX = pointer to state (16 bytes)

    ; Load AES state
    movdqu xmm0, xmmword ptr [rcx]

    ; Load ShiftRows permutation mask
    movdqu xmm1, xmmword ptr [ShiftRowsMask]

    ; Rearrange all 16 bytes
    pshufb xmm0, xmm1

    ; Save state in-place
    movdqu xmmword ptr [rcx], xmm0

    ret

ASM_ShiftRows ENDP

; ---------------------------------------------------------------------------
; ASM_MixColumns - Transform all four AES columns using SIMD in GF(2^8).
;
; Input:
;   RCX = valid pointer to a writable 16-byte State (bytes 00h-FFh).
;
; Output:
;   [RCX] = transformed State, in-place (16 bytes, each 00h-FFh).
;   No return value.
;
; Modified registers:
;   XMM0 = original State.
;   XMM1 = State multiplied by 2, then XOR accumulator / final result.
;   XMM2 = State multiplied by 3, rotated by 1 within each column.
;   XMM3 = original State rotated by 2 within each column.
;   XMM4 = original State rotated by 3 within each column.
;   XMM5 = overflow mask (00h/FFh), then reduction mask (00h/1Bh).
;   RCX is preserved.
;
; Modified flags:
;   None
; ---------------------------------------------------------------------------
ASM_MixColumns PROC

    ; Load the complete AES State.
    movdqu xmm0, xmmword ptr [rcx]


    ; ------------------------------------------------
    ; Multiply all 16 bytes by 2 in GF(2^8).
    ; ------------------------------------------------

    movdqa xmm1, xmm0

    ; Create overflow mask by comparing signed bytes.
    ; 0 > value means that the highest bit is set.
    pxor xmm5, xmm5
    pcmpgtb xmm5, xmm0 ; Will set FF if value in that BYTE has 1 on sign bit

    ; Multiply every byte by 2.
    paddb xmm1, xmm1

    ; Apply 1Bh only to bytes that overflowed.
    pand xmm5, xmmword ptr [ReductionMask]
    pxor xmm1, xmm5


    ; ------------------------------------------------
    ; Multiply all 16 bytes by 3.
    ; MultiplyBy3(x) = MultiplyBy2(x) XOR x
    ; ------------------------------------------------

    movdqa xmm2, xmm1
    pxor xmm2, xmm0


    ; ------------------------------------------------
    ; Rearrange bytes according to MixColumns matrix.
    ; ------------------------------------------------

    ; xmm1 holds 02* and doesnt require rotating its already in good positions

    ; Prepare 03*a1, 03*a2, 03*a3, 03*a0.
    pshufb xmm2, xmmword ptr [RotateColumn1]

    ; Prepare a2, a3, a0, a1.
    movdqa xmm3, xmm0
    pshufb xmm3, xmmword ptr [RotateColumn2]

    ; Prepare a3, a0, a1, a2.
    movdqa xmm4, xmm0
    pshufb xmm4, xmmword ptr [RotateColumn3]


    ; ------------------------------------------------
    ; Combine all four vectors using XOR.
    ;
    ; b0 = 02*a0 XOR 03*a1 XOR a2 XOR a3
    ; b1 = 02*a1 XOR 03*a2 XOR a3 XOR a0
    ; b2 = 02*a2 XOR 03*a3 XOR a0 XOR a1
    ; b3 = 02*a3 XOR 03*a0 XOR a1 XOR a2
    ; ------------------------------------------------

    pxor xmm1, xmm2
    pxor xmm1, xmm3
    pxor xmm1, xmm4

    ; Store all four transformed columns.
    movdqu xmmword ptr [rcx], xmm1

    ret

ASM_MixColumns ENDP

; Stack frame layout:
; RSP +  0 - 31 = Shadow space (32 bytes)
; RSP + 32 - 39 = State pointer
; RSP + 40 - 47 = Round keys pointer
; RSP + 48 - 55 = Round counter

; EQU defines stack aliases, not separate storage.

STATE_PTR      EQU QWORD PTR [rsp + 32]
ROUND_KEYS_PTR EQU QWORD PTR [rsp + 40]
ROUND_COUNTER  EQU QWORD PTR [rsp + 48]

; ---------------------------------------------------------------------------
; ASM_Cipher - Encrypt one 128-bit block using AES-128.
;
; Input:
;   RCX = valid pointer to a writable 16-byte State (bytes 00h-FFh).
;   RDX = valid pointer to 176 readable expanded key bytes (11 round keys).
;   State and round-key buffers must not overlap.
;
; Output:
;   [RCX] = encrypted 16-byte State, in-place (bytes 00h-FFh).
;   Expanded round keys unchanged; no return value.
;
; Modified registers:
;   RAX = S-Box scratch / round-key offset (16-144 during rounds 1-9).
;   RDX = S-Box address / selected round-key address.
;   XMM0-XMM5 = transformation scratch registers.
;   RCX is reloaded before calls and retains the original State pointer
;   with the current helper implementations.
;   RSP is adjusted temporarily and restored before RET.
;
; Modified flags:
;   CF, PF, AF, ZF, SF, OF (SUB, SHL, ADD, INC, CMP).
;   Final arithmetic flag values are not an output of the procedure.
;
; ---------------------------------------------------------------------------
ASM_Cipher PROC FRAME
    ; The State is modified in-place.

    ; Allocate 32 bytes of shadow space and
    ; 24 bytes for local variables.
    ; Maintain 16-byte stack alignment.
    sub rsp, 56
    .allocstack 56
    .endprolog

    ; Save input pointers on the stack.
    mov STATE_PTR, rcx
    mov ROUND_KEYS_PTR, rdx

    ; Initial AddRoundKey
    call ASM_AddRoundKey

    ; Start from round 1
    mov ROUND_COUNTER, 1

cipher_loop:
    ; Standard AES rounds (1-9).

    ; Replace every State byte using the S-Box.
    mov rcx, STATE_PTR
    call ASM_SubBytes

    ; Cyclically shift the rows of the State.
    mov rcx, STATE_PTR
    call ASM_ShiftRows

    ; Transform all four State columns using SIMD.
    mov rcx, STATE_PTR
    call ASM_MixColumns

    mov rcx, STATE_PTR
    mov rdx, ROUND_KEYS_PTR

    mov rax, ROUND_COUNTER
    shl rax, 4
    add rdx, rax

    call ASM_AddRoundKey

    ; Increment to next round
    inc ROUND_COUNTER

    ; Repeat until all 9 standard rounds are completed.
    cmp ROUND_COUNTER, 10
    jb cipher_loop

    ; Final AES round (Round 10).
    ; MixColumns is skipped.
    mov rcx, STATE_PTR
    call ASM_SubBytes

    mov rcx, STATE_PTR
    call ASM_ShiftRows

    mov rcx, STATE_PTR
    mov rdx, ROUND_KEYS_PTR
    add rdx, 160

    call ASM_AddRoundKey

    add rsp, 56
    ret

ASM_Cipher ENDP

; ASM_CryptCTR stack frame (104 bytes):
; RSP +  0 - 31 = Outgoing shadow space (32 bytes).
; RSP + 32 - 63 = Four 8-byte local variables.
; RSP + 64 - 79 = Counter block (16 bytes).
; RSP + 80 - 95 = Keystream block (16 bytes).
; RSP + 96 -103 = Alignment padding (8 bytes).
; EQU aliases refer to storage reserved by SUB RSP, 104.
CTR_DATA_PTR      EQU QWORD PTR [rsp + 32]
CTR_DATA_SIZE     EQU QWORD PTR [rsp + 40]
CTR_KEYS_PTR      EQU QWORD PTR [rsp + 48]
CTR_OFFSET        EQU QWORD PTR [rsp + 56]

CTR_COUNTER       EQU [rsp + 64]
CTR_KEYSTREAM     EQU [rsp + 80]
CTR_KEYSTREAM_BYTE EQU BYTE PTR [rsp + r10 + 80]

; Last four bytes of CTR_COUNTER: unsigned 32-bit big-endian counter.
; Each byte ranges from 00h to FFh. B3 is incremented first.
CTR_COUNT_B0      EQU BYTE PTR [rsp + 76]
CTR_COUNT_B1      EQU BYTE PTR [rsp + 77]
CTR_COUNT_B2      EQU BYTE PTR [rsp + 78]
CTR_COUNT_B3      EQU BYTE PTR [rsp + 79]

; ---------------------------------------------------------------------------
; ASM_CryptCTR - Encrypt or decrypt a buffer in-place using AES-128-CTR.
;
; Input:
;   RCX = writable data buffer address, valid for RDX bytes (00h-FFh).
;   RDX = unsigned 64-bit byte count N, 0 <= N <= 16*(2^32-C),
;         where C is the initial unsigned 32-bit counter value.
;   R8  = readable expanded round-key buffer (176 bytes).
;   R9  = readable 16-byte initial counter block: 12-byte nonce and
;         4-byte big-endian counter C (0-FFFFFFFFh).
;   Data must not overlap the key schedule or initial counter buffers.
;
; Output:
;   Data buffer = input XOR keystream, in-place (N bytes, each 00h-FFh).
;   Key schedule and initial counter unchanged; no return value.
;
; Modified registers:
;   RAX = processed byte offset / AES scratch / current keystream byte (AL).
;   RCX = local keystream address for ASM_Cipher.
;   RDX = key schedule / current data block address.
;   R10 = partial-block byte index (0-15 including loop termination).
;   R11 = remaining bytes, then bytes to process (1-16 per block).
;   XMM0-XMM5 = counter, keystream and AES transformation scratch.
;   RSP is adjusted temporarily and restored before RET.
;   R8 and R9 remain unchanged with the current helper implementations.
;
; Modified flags:
;   CF, PF, AF, ZF, SF, OF (arithmetic, comparisons, XOR and INC).
;   AF is undefined after scalar XOR; final flags are not an output.
;
; ---------------------------------------------------------------------------
ASM_CryptCTR PROC FRAME

    ; RCX = data pointer
    ; RDX = data size in bytes
    ; R8  = expanded round keys pointer (176 bytes)
    ; R9  = initial counter pointer (16 bytes)

    ; Reserve shadow space and local storage
    sub rsp, 104
    .allocstack 104
    .endprolog

    ; Save input arguments.
    mov CTR_DATA_PTR, rcx
    mov CTR_DATA_SIZE, rdx
    mov CTR_KEYS_PTR, r8

    ; Start at byte offset 0
    mov CTR_OFFSET, 0

    ; Copy initial counter
    movdqu xmm0, xmmword ptr [r9]
    movdqu xmmword ptr CTR_COUNTER, xmm0

ctr_loop:

    ; Stop when all bytes have been processed.
    mov rax, CTR_OFFSET
    cmp rax, CTR_DATA_SIZE
    jae ctr_done

    ; Copy the counter to the keystream buffer.
    movdqu xmm0, xmmword ptr CTR_COUNTER
    movdqu xmmword ptr CTR_KEYSTREAM, xmm0

    ; Generate keystream by encrypting the counter.
    lea rcx, CTR_KEYSTREAM
    mov rdx, CTR_KEYS_PTR
    call ASM_Cipher

    ; Calculate bytes remaining
    mov r11, CTR_DATA_SIZE
    sub r11, CTR_OFFSET

    ; Process at most one AES block (16 bytes).
    cmp r11, 16
    jbe ctr_size_ready
    mov r11, 16

ctr_size_ready:

    ; Get pointer to current data block
    mov rdx, CTR_DATA_PTR
    add rdx, CTR_OFFSET

    ; Full blocks use SIMD XOR; partial blocks use scalar XOR.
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

    ; Stop if this was the last block.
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

ASM_CryptCTR ENDP

END