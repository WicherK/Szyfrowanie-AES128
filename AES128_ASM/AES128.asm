.code

PUBLIC ASM_AddRoundKey

ASM_AddRoundKey PROC

    ; RCX = pointer to state (16 bytes)
    ; RDX = pointer to round key (16 bytes)

    xor r8, r8                 ; i = 0

loop_start:

    mov al, byte ptr [rcx + r8] ; state[i]
    xor al, byte ptr [rdx + r8] ; state[i] XOR roundKey[i]
    mov byte ptr [rcx + r8], al ; state[i] = result

    inc r8                      ; i++

    cmp r8, 16
    jl loop_start

    ret

ASM_AddRoundKey ENDP

END