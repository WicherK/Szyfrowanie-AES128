.const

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
ShiftRowsMask BYTE 00h, 05h, 0Ah, 0Fh
              BYTE 04h, 09h, 0Eh, 03h
              BYTE 08h, 0Dh, 02h, 07h
              BYTE 0Ch, 01h, 06h, 0Bh

.code

PUBLIC ASM_Cipher
PUBLIC ASM_CryptCTR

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

ASM_SubBytes PROC

    ; RCX = pointer to state (16 bytes)
    ; R8D is our index of byte in state

    xor r8d, r8d ; now r8d = 0
    lea rdx, S_BOX ; rdx = address of first element in S_BOX

subbytes_loop:

    movzx eax, byte ptr [rcx + r8] ; rax = state[i]
    mov al, byte ptr [rdx + rax] ; al = S_BOX[state[i]]
    mov byte ptr [rcx + r8], al ; state[i] = al

    inc r8 ; increment index
    cmp r8, 16 ; if < 16 we continue the loop
    jb subbytes_loop

    ret

ASM_SubBytes ENDP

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

MultiplyBy2 PROC

    ; AL = input byte
    ; AL = result

    shl al, 1 ; we do shift left by one, it means multiply by 2
    jnc multiply_done ; JNC = Jump if No Carry. If there was no carry we can end

    xor al, 1Bh ; if there was carry we need to add reduction polynominal in GF(2^8).

multiply_done:
    ret

MultiplyBy2 ENDP

ASM_MixColumns PROC FRAME

    ; Reserve shadow space and align the stack.
    sub rsp, 40
    .allocstack 40
    .endprolog

    xor r8d, r8d            ; Column offset = 0

column_loop:

    ; Load the original column bytes.
    mov r9b,  byte ptr [rcx + r8]       ; a0
    mov r10b, byte ptr [rcx + r8 + 1]   ; a1
    mov r11b, byte ptr [rcx + r8 + 2]   ; a2
    mov dl,   byte ptr [rcx + r8 + 3]   ; a3


    ; ------------------------------------------------------------------------
    ; b0 = 02*a0 XOR 03*a1 XOR a2 XOR a3
    ; ------------------------------------------------------------------------

    mov al, r9b
    call MultiplyBy2        ; AL = 02*a0
    mov ah, al              ; AH = 02*a0

    mov al, r10b
    call MultiplyBy2        ; AL = 02*a1
    xor al, r10b            ; AL = 03*a1

    xor al, ah              ; XOR 02*a0
    xor al, r11b            ; XOR a2
    xor al, dl              ; XOR a3

    mov byte ptr [rcx + r8], al       ; Store b0


    ; ------------------------------------------------------------------------
    ; b1 = a0 XOR 02*a1 XOR 03*a2 XOR a3
    ; ------------------------------------------------------------------------

    mov al, r10b
    call MultiplyBy2        ; AL = 02*a1
    mov ah, al              ; AH = 02*a1

    mov al, r11b
    call MultiplyBy2        ; AL = 02*a2
    xor al, r11b            ; AL = 03*a2

    xor al, r9b             ; XOR a0
    xor al, ah              ; XOR 02*a1
    xor al, dl              ; XOR a3

    mov byte ptr [rcx + r8 + 1], al   ; Store b1


    ; ------------------------------------------------------------------------
    ; b2 = a0 XOR a1 XOR 02*a2 XOR 03*a3
    ; ------------------------------------------------------------------------

    mov al, r11b
    call MultiplyBy2        ; AL = 02*a2
    mov ah, al              ; AH = 02*a2

    mov al, dl
    call MultiplyBy2        ; AL = 02*a3
    xor al, dl              ; AL = 03*a3

    xor al, r9b             ; XOR a0
    xor al, r10b            ; XOR a1
    xor al, ah              ; XOR 02*a2

    mov byte ptr [rcx + r8 + 2], al   ; Store b2


    ; ------------------------------------------------------------------------
    ; b3 = 03*a0 XOR a1 XOR a2 XOR 02*a3
    ; ------------------------------------------------------------------------

    mov al, dl
    call MultiplyBy2        ; AL = 02*a3
    mov ah, al              ; AH = 02*a3

    mov al, r9b
    call MultiplyBy2        ; AL = 02*a0
    xor al, r9b             ; AL = 03*a0

    xor al, r10b            ; XOR a1
    xor al, r11b            ; XOR a2
    xor al, ah              ; XOR 02*a3

    mov byte ptr [rcx + r8 + 3], al   ; Store b3


    ; Move to the next column (4 bytes).
    add r8, 4
    cmp r8, 16
    jb column_loop

    add rsp, 40
    ret

ASM_MixColumns ENDP

STATE_PTR      EQU QWORD PTR [rsp + 32]
ROUND_KEYS_PTR EQU QWORD PTR [rsp + 40]
ROUND_COUNTER  EQU QWORD PTR [rsp + 48]

ASM_Cipher PROC FRAME

    sub rsp, 56
    .allocstack 56
    .endprolog

    ; Save arguments
    mov STATE_PTR, rcx
    mov ROUND_KEYS_PTR, rdx

    ; Initial AddRoundKey
    call ASM_AddRoundKey

    ; Start from round 1
    mov ROUND_COUNTER, 1

cipher_loop:

    mov rcx, STATE_PTR
    call ASM_SubBytes

    mov rcx, STATE_PTR
    call ASM_ShiftRows

    mov rcx, STATE_PTR
    call ASM_MixColumns

    mov rcx, STATE_PTR
    mov rdx, ROUND_KEYS_PTR

    mov rax, ROUND_COUNTER
    shl rax, 4
    add rdx, rax

    call ASM_AddRoundKey

    inc ROUND_COUNTER
    cmp ROUND_COUNTER, 10
    jb cipher_loop

    ; Final round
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