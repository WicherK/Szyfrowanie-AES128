AES_BLOCK_SIZE EQU 16
AES_ROUNDS EQU 10
ROUND_KEYS_SIZE EQU 176

.code

PUBLIC ASM_AESNI_Cipher
PUBLIC ASM_AESNI_CryptCTR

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

    movdqu xmm1, xmmword ptr [rdx]

    aesenc xmm0, xmm1

    add rdx, AES_BLOCK_SIZE

    dec r8d
    jnz AES_Round_Loop

    ; Execute final AES round
    movdqu xmm1, xmmword ptr [rdx]

    aesenclast xmm0, xmm1

    ; Store encrypted state
    movdqu xmmword ptr [rcx], xmm0

    ret

ASM_AESNI_Cipher ENDP

CTR_DATA_PTR      EQU QWORD PTR [rsp + 32]
CTR_DATA_SIZE     EQU QWORD PTR [rsp + 40]
CTR_KEYS_PTR      EQU QWORD PTR [rsp + 48]
CTR_OFFSET        EQU QWORD PTR [rsp + 56]

CTR_COUNTER       EQU [rsp + 64]
CTR_KEYSTREAM     EQU [rsp + 80]
CTR_KEYSTREAM_BYTE EQU BYTE PTR [rsp + r10 + 80]

CTR_COUNT_B0      EQU BYTE PTR [rsp + 76]
CTR_COUNT_B1      EQU BYTE PTR [rsp + 77]
CTR_COUNT_B2      EQU BYTE PTR [rsp + 78]
CTR_COUNT_B3      EQU BYTE PTR [rsp + 79]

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