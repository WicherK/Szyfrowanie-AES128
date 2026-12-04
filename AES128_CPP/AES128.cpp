// ============================================================================
// Project:       AES-128 File Encryption
// Course:        Języki Asemblerowe
//
// Author:        kw316202
// Semester:      5
// Academic Year: 2026/2027
// Date:          04.12.2026
// Version:       1.0.0
//
// Description:
// Implementation of the AES-128 symmetric block cipher in C++.
// The algorithm operates on 128-bit data blocks using a 128-bit key
// and performs 10 encryption rounds.
//
// File description:
// Reference implementation of the AES-128 algorithm, including key
// expansion, forward and inverse transformations, block encryption
// and decryption, and arithmetic operations in GF(2^8).
//
// The implementation also supports CTR (Counter Mode), using a
// 96-bit nonce and a 32-bit counter, allowing encryption and decryption
// of arbitrary-sized data buffers using the same function.

#include "AES128.h"
#include "Utils.h"

// Substitution table, called an S - box
const uint8_t S_BOX[256] =
{
    0x63, 0x7C, 0x77, 0x7B, 0xF2, 0x6B, 0x6F, 0xC5,
    0x30, 0x01, 0x67, 0x2B, 0xFE, 0xD7, 0xAB, 0x76,
    0xCA, 0x82, 0xC9, 0x7D, 0xFA, 0x59, 0x47, 0xF0,
    0xAD, 0xD4, 0xA2, 0xAF, 0x9C, 0xA4, 0x72, 0xC0,
    0xB7, 0xFD, 0x93, 0x26, 0x36, 0x3F, 0xF7, 0xCC,
    0x34, 0xA5, 0xE5, 0xF1, 0x71, 0xD8, 0x31, 0x15,
    0x04, 0xC7, 0x23, 0xC3, 0x18, 0x96, 0x05, 0x9A,
    0x07, 0x12, 0x80, 0xE2, 0xEB, 0x27, 0xB2, 0x75,
    0x09, 0x83, 0x2C, 0x1A, 0x1B, 0x6E, 0x5A, 0xA0,
    0x52, 0x3B, 0xD6, 0xB3, 0x29, 0xE3, 0x2F, 0x84,
    0x53, 0xD1, 0x00, 0xED, 0x20, 0xFC, 0xB1, 0x5B,
    0x6A, 0xCB, 0xBE, 0x39, 0x4A, 0x4C, 0x58, 0xCF,
    0xD0, 0xEF, 0xAA, 0xFB, 0x43, 0x4D, 0x33, 0x85,
    0x45, 0xF9, 0x02, 0x7F, 0x50, 0x3C, 0x9F, 0xA8,
    0x51, 0xA3, 0x40, 0x8F, 0x92, 0x9D, 0x38, 0xF5,
    0xBC, 0xB6, 0xDA, 0x21, 0x10, 0xFF, 0xF3, 0xD2,
    0xCD, 0x0C, 0x13, 0xEC, 0x5F, 0x97, 0x44, 0x17,
    0xC4, 0xA7, 0x7E, 0x3D, 0x64, 0x5D, 0x19, 0x73,
    0x60, 0x81, 0x4F, 0xDC, 0x22, 0x2A, 0x90, 0x88,
    0x46, 0xEE, 0xB8, 0x14, 0xDE, 0x5E, 0x0B, 0xDB,
    0xE0, 0x32, 0x3A, 0x0A, 0x49, 0x06, 0x24, 0x5C,
    0xC2, 0xD3, 0xAC, 0x62, 0x91, 0x95, 0xE4, 0x79,
    0xE7, 0xC8, 0x37, 0x6D, 0x8D, 0xD5, 0x4E, 0xA9,
    0x6C, 0x56, 0xF4, 0xEA, 0x65, 0x7A, 0xAE, 0x08,
    0xBA, 0x78, 0x25, 0x2E, 0x1C, 0xA6, 0xB4, 0xC6,
    0xE8, 0xDD, 0x74, 0x1F, 0x4B, 0xBD, 0x8B, 0x8A,
    0x70, 0x3E, 0xB5, 0x66, 0x48, 0x03, 0xF6, 0x0E,
    0x61, 0x35, 0x57, 0xB9, 0x86, 0xC1, 0x1D, 0x9E,
    0xE1, 0xF8, 0x98, 0x11, 0x69, 0xD9, 0x8E, 0x94,
    0x9B, 0x1E, 0x87, 0xE9, 0xCE, 0x55, 0x28, 0xDF,
    0x8C, 0xA1, 0x89, 0x0D, 0xBF, 0xE6, 0x42, 0x68,
    0x41, 0x99, 0x2D, 0x0F, 0xB0, 0x54, 0xBB, 0x16
};

// Inverse Substitution Box (InvSBox) - AES-128
const uint8_t INV_S_BOX[256] =
{
    0x52, 0x09, 0x6A, 0xD5, 0x30, 0x36, 0xA5, 0x38,
    0xBF, 0x40, 0xA3, 0x9E, 0x81, 0xF3, 0xD7, 0xFB,
    0x7C, 0xE3, 0x39, 0x82, 0x9B, 0x2F, 0xFF, 0x87,
    0x34, 0x8E, 0x43, 0x44, 0xC4, 0xDE, 0xE9, 0xCB,
    0x54, 0x7B, 0x94, 0x32, 0xA6, 0xC2, 0x23, 0x3D,
    0xEE, 0x4C, 0x95, 0x0B, 0x42, 0xFA, 0xC3, 0x4E,
    0x08, 0x2E, 0xA1, 0x66, 0x28, 0xD9, 0x24, 0xB2,
    0x76, 0x5B, 0xA2, 0x49, 0x6D, 0x8B, 0xD1, 0x25,
    0x72, 0xF8, 0xF6, 0x64, 0x86, 0x68, 0x98, 0x16,
    0xD4, 0xA4, 0x5C, 0xCC, 0x5D, 0x65, 0xB6, 0x92,
    0x6C, 0x70, 0x48, 0x50, 0xFD, 0xED, 0xB9, 0xDA,
    0x5E, 0x15, 0x46, 0x57, 0xA7, 0x8D, 0x9D, 0x84,
    0x90, 0xD8, 0xAB, 0x00, 0x8C, 0xBC, 0xD3, 0x0A,
    0xF7, 0xE4, 0x58, 0x05, 0xB8, 0xB3, 0x45, 0x06,
    0xD0, 0x2C, 0x1E, 0x8F, 0xCA, 0x3F, 0x0F, 0x02,
    0xC1, 0xAF, 0xBD, 0x03, 0x01, 0x13, 0x8A, 0x6B,
    0x3A, 0x91, 0x11, 0x41, 0x4F, 0x67, 0xDC, 0xEA,
    0x97, 0xF2, 0xCF, 0xCE, 0xF0, 0xB4, 0xE6, 0x73,
    0x96, 0xAC, 0x74, 0x22, 0xE7, 0xAD, 0x35, 0x85,
    0xE2, 0xF9, 0x37, 0xE8, 0x1C, 0x75, 0xDF, 0x6E,
    0x47, 0xF1, 0x1A, 0x71, 0x1D, 0x29, 0xC5, 0x89,
    0x6F, 0xB7, 0x62, 0x0E, 0xAA, 0x18, 0xBE, 0x1B,
    0xFC, 0x56, 0x3E, 0x4B, 0xC6, 0xD2, 0x79, 0x20,
    0x9A, 0xDB, 0xC0, 0xFE, 0x78, 0xCD, 0x5A, 0xF4,
    0x1F, 0xDD, 0xA8, 0x33, 0x88, 0x07, 0xC7, 0x31,
    0xB1, 0x12, 0x10, 0x59, 0x27, 0x80, 0xEC, 0x5F,
    0x60, 0x51, 0x7F, 0xA9, 0x19, 0xB5, 0x4A, 0x0D,
    0x2D, 0xE5, 0x7A, 0x9F, 0x93, 0xC9, 0x9C, 0xEF,
    0xA0, 0xE0, 0x3B, 0x4D, 0xAE, 0x2A, 0xF5, 0xB0,
    0xC8, 0xEB, 0xBB, 0x3C, 0x83, 0x53, 0x99, 0x61,
    0x17, 0x2B, 0x04, 0x7E, 0xBA, 0x77, 0xD6, 0x26,
    0xE1, 0x69, 0x14, 0x63, 0x55, 0x21, 0x0C, 0x7D
};

// Round-Contans
const uint8_t RCON[10][4] =
{
    { 0x01, 0x00, 0x00, 0x00 },
    { 0x02, 0x00, 0x00, 0x00 },
    { 0x04, 0x00, 0x00, 0x00 },
    { 0x08, 0x00, 0x00, 0x00 },
    { 0x10, 0x00, 0x00, 0x00 },
    { 0x20, 0x00, 0x00, 0x00 },
    { 0x40, 0x00, 0x00, 0x00 },
    { 0x80, 0x00, 0x00, 0x00 },
    { 0x1B, 0x00, 0x00, 0x00 },
    { 0x36, 0x00, 0x00, 0x00 }
};

// ---------------------------------------------------------------------------
// KeyExpansion - Expand a 128-bit master key into 11 round keys.
// Input:
//   key - readable 16-byte master key; bytes 0x00-0xFF.
//   roundKeys - writable buffer of at least 176 bytes; must not overlap key.
// Output:
//   roundKeys - 176 bytes (44 words, 11 round keys), each 0x00-0xFF.
//   Return: none (void).
// ---------------------------------------------------------------------------
void KeyExpansion(const uint8_t* key, uint8_t* roundKeys)
{
    // First 16 bytes are original key
    for (int i = 0; i < AES_KEY_SIZE; i++)
    {
        roundKeys[i] = key[i];
    }

    // Curent word set to 4 because 0 1 2 3 word are from original key
    int currentWord = 4;
    int rconIndex = 0;

    uint8_t tempWord[4];
    uint8_t firstByte = 0;

    while (currentWord < 44)
    {
        // We copy (currentWord - 1) word to temp word
        for (int i = 0; i < 4; i++)
        {
            tempWord[i] = roundKeys[(currentWord - 1) * 4 + i];
        }

        // We do special transformation every 4th word
        if (currentWord % 4 == 0)
        {
            // Rot word
            firstByte = tempWord[0];
            tempWord[0] = tempWord[1];
            tempWord[1] = tempWord[2];
            tempWord[2] = tempWord[3];
            tempWord[3] = firstByte;

            // Sub Word - we change original value with value in SBOX array
            for (int i = 0; i < 4; i++)
            {
                tempWord[i] = S_BOX[tempWord[i]];
            }

            // RCON
            // Calculate current RCon Index - every 4 word we start next round
            rconIndex = currentWord / 4 - 1;

            // We do XOR operation with every byte in word with 4 bytes in RCON table
            for (int i = 0; i < 4; i++)
            {
                tempWord[i] ^= RCON[rconIndex][i];
            }
        }

        // Temp word XOR with previous 4th word
        for (int i = 0; i < 4; i++)
        {
            roundKeys[currentWord * 4 + i] = roundKeys[(currentWord - 4) * 4 + i] ^ tempWord[i];
        }

        currentWord++;
    }
}

// ---------------------------------------------------------------------------
// AddRoundKey - XOR the State with the selected 128-bit round key.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
//   roundKeys - readable 176-byte expanded key buffer; bytes 0x00-0xFF.
//   round - round key index in the range 0-10.
// Output:
//   state - modified in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void AddRoundKey(uint8_t* state, const uint8_t* roundKeys, const int round)
{
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        state[i] ^= roundKeys[round * AES_BLOCK_SIZE + i];
    }
}

// ---------------------------------------------------------------------------
// SubBytes - Substitute every State byte using the AES S-box.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
// Output:
//   state - substituted in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void SubBytes(uint8_t* state)
{
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        state[i] = S_BOX[state[i]];
    }
}

// ---------------------------------------------------------------------------
// InvSubBytes - Reverse SubBytes using the inverse AES S-box.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
// Output:
//   state - inverse-substituted in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void InvSubBytes(uint8_t* state)
{
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        state[i] = INV_S_BOX[state[i]];
    }
}

// ---------------------------------------------------------------------------
// ShiftRows - Rotate State rows 0, 1, 2 and 3 left by 0, 1, 2 and 3 bytes.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
// Output:
//   state - permuted in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void ShiftRows(uint8_t* state)
{
    /* Preview of data

        0   4   8   12
        1   5   9   13
        2   6   10  14
        3   7   11  15

    */

    // We stard shifting from second row

    // Shift left by 1
    uint8_t temp = state[1];
    state[1] = state[5];
    state[5] = state[9];
    state[9] = state[13];
    state[13] = temp;

    // Third row shift
    // Shift left by 2
    std::swap(state[2], state[10]);
    std::swap(state[6], state[14]);

    // Fourth row shift
    // Shift left by 3
    temp = state[15];

    state[15] = state[11];
    state[11] = state[7];
    state[7] = state[3];
    state[3] = temp;
}


// ---------------------------------------------------------------------------
// InvShiftRows - Reverse ShiftRows by rotating each row right by its row index.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
// Output:
//   state - inverse-permuted in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void InvShiftRows(uint8_t* state)
{
    // We stard shifting from second row

    /* Preview of data

        0   4   8   12
        1   5   9   13
        2   6   10  14
        3   7   11  15

    */

    // Shift right by 1
    uint8_t temp = state[13];
    state[13] = state[9];
    state[9] = state[5];
    state[5] = state[1];
    state[1] = temp;

    // Third row shift
    // Shift right by 2
    std::swap(state[14], state[6]);
    std::swap(state[2], state[10]);

    // Fourth row shift
    // Shift right by 3
    temp = state[15];

    state[15] = state[3];
    state[3] = state[7];
    state[7] = state[11];
    state[11] = temp;
}



// ---------------------------------------------------------------------------
// MultiplyBy2 - Multiply a byte by 2 in GF(2^8) using the AES reduction polynomial.
// Input:
//   value - field element in the range 0x00-0xFF.
// Output:
//   Return: (2 * value) in GF(2^8), range 0x00-0xFF.
// ---------------------------------------------------------------------------
// 
// Multiply by 2 in Galois Field 2^8
// Let's say after calculation on 8 bit value, we have carry on 9th bit.
// We remove 9th bit and after
// We XOR the result with constant reduction polynomial in AES it is m(x) = x^8 + x^4 + x^3 + x + 1
uint8_t MultiplyBy2(const uint8_t value)
{
    // Check if shifting will create a 9th bit
    bool overflow = value & 0x80;

    // Multiply by 2
    uint8_t result = value << 1;

    // Polynomial reduction in GF(2^8)
    if (overflow)
    {
        result ^= 0x1B;
    }

    return result;
}

// ---------------------------------------------------------------------------
// MultiplyBy3 - Multiply a byte by 3 in GF(2^8) using the AES reduction polynomial.
// Input:
//   value - field element in the range 0x00-0xFF.
// Output:
//   Return: (3 * value) in GF(2^8), range 0x00-0xFF.
// ---------------------------------------------------------------------------

/* MixColumns Math stuff, crazy shit */
// To handle mulitplication by 3 we can re-use the multiply by 2 function
// Example: 3*a=(2 + 1)a= 2a + a but in Galios Field 2^8 we treat adding as XOR so
// 2a XOR a
uint8_t MultiplyBy3(const uint8_t value)
{
    return MultiplyBy2(value) ^ value;
}

/* Multiplications needed for inverse mix columns */
// 9*a = 8*a XOR a
uint8_t MultiplyBy9(uint8_t value)
{
    uint8_t x2 = MultiplyBy2(value);
    uint8_t x4 = MultiplyBy2(x2);
    uint8_t x8 = MultiplyBy2(x4);

    return x8 ^ value;
}

// 11*a = 8*a XOR 2*a XOR a
uint8_t MultiplyBy11(uint8_t value)
{
    uint8_t x2 = MultiplyBy2(value);
    uint8_t x4 = MultiplyBy2(x2);
    uint8_t x8 = MultiplyBy2(x4);

    return x8 ^ x2 ^ value;
}

// 13*a = 8*a XOR 4*a XOR a
uint8_t MultiplyBy13(uint8_t value)
{
    uint8_t x2 = MultiplyBy2(value);
    uint8_t x4 = MultiplyBy2(x2);
    uint8_t x8 = MultiplyBy2(x4);

    return x8 ^ x4 ^ value;
}

// 14*a = 8*a XOR 4*a XOR 2*a
uint8_t MultiplyBy14(uint8_t value)
{
    uint8_t x2 = MultiplyBy2(value);
    uint8_t x4 = MultiplyBy2(x2);
    uint8_t x8 = MultiplyBy2(x4);

    return x8 ^ x4 ^ x2;
}

// ---------------------------------------------------------------------------
// MixColumns - Multiply each State column by the AES forward matrix in GF(2^8).
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
// Output:
//   state - mixed in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void MixColumns(uint8_t* state)
{
    // Process each column
    for (int col = 0; col < 4; col++)
    {
        int columnNumber = col * 4;

        // Save original bytes of current column
        // columnnumber + i where "i" is row index
        uint8_t a0 = state[columnNumber];
        uint8_t a1 = state[columnNumber + 1];
        uint8_t a2 = state[columnNumber + 2];
        uint8_t a3 = state[columnNumber + 3];

        // Matrix multiplication in GF(2^8)
        state[columnNumber] = MultiplyBy2(a0) ^ MultiplyBy3(a1) ^ a2 ^ a3;

        state[columnNumber + 1] = a0 ^ MultiplyBy2(a1) ^ MultiplyBy3(a2) ^ a3;

        state[columnNumber + 2] = a0 ^ a1 ^ MultiplyBy2(a2) ^ MultiplyBy3(a3);

        state[columnNumber + 3] = MultiplyBy3(a0) ^ a1 ^ a2 ^ MultiplyBy2(a3);
    }
}

// ---------------------------------------------------------------------------
// InvMixColumns - Multiply each State column by the AES inverse matrix in GF(2^8).
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
// Output:
//   state - inverse-mixed in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void InvMixColumns(uint8_t* state)
{
    // Process each column
    for (int col = 0; col < 4; col++)
    {
        int columnNumber = col * 4;

        // Save original bytes of current column
        // columnnumber + i where "i" is row index
        uint8_t a0 = state[columnNumber];
        uint8_t a1 = state[columnNumber + 1];
        uint8_t a2 = state[columnNumber + 2];
        uint8_t a3 = state[columnNumber + 3];

        // Inverse matrix multiplication in GF(2^8)
        state[columnNumber] = MultiplyBy14(a0) ^ MultiplyBy11(a1) ^ MultiplyBy13(a2) ^ MultiplyBy9(a3);

        state[columnNumber + 1] = MultiplyBy9(a0) ^ MultiplyBy14(a1) ^ MultiplyBy11(a2) ^ MultiplyBy13(a3);

        state[columnNumber + 2] = MultiplyBy13(a0) ^ MultiplyBy9(a1) ^ MultiplyBy14(a2) ^ MultiplyBy11(a3);

        state[columnNumber + 3] = MultiplyBy11(a0) ^ MultiplyBy13(a1) ^ MultiplyBy9(a2) ^ MultiplyBy14(a3);
    }
}

// ---------------------------------------------------------------------------
// Cipher - Encrypt a single 128-bit block using 10 AES-128 rounds.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
//   roundKeys - readable 176-byte expanded key buffer; bytes 0x00-0xFF.
// Output:
//   state - ciphertext written in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void Cipher(uint8_t* state, const uint8_t* roundKeys)
{
    // Add round key for round 0 - Inital Round
    AddRoundKey(state, roundKeys, 0);

    // 9 rounds in total
    for (int i = 1; i < AES_ROUNDS; i++)
    {
        // Subytes
        SubBytes(state);

        // Shift rows
        ShiftRows(state);

        // Mix columns
        MixColumns(state);

        // Add round key
        AddRoundKey(state, roundKeys, i);
    }

    // 10th round - the special one in which we skip the mix columns stage
    SubBytes(state);
    ShiftRows(state);
    AddRoundKey(state, roundKeys, AES_ROUNDS);
}

// ---------------------------------------------------------------------------
// InvCipher - Decrypt a single 128-bit block using the inverse AES-128 rounds.
// Input:
//   state - writable 16-byte AES State in column-major order; bytes 0x00-0xFF.
//   roundKeys - readable 176-byte expanded key buffer; bytes 0x00-0xFF.
// Output:
//   state - plaintext written in-place (16 bytes, 0x00-0xFF per byte).
//   Return: none (void).
// ---------------------------------------------------------------------------
void InvCipher(uint8_t* state, const uint8_t* roundKeys)
{
    // 10th round - the special one in which we skip the mix columns stage
    AddRoundKey(state, roundKeys, AES_ROUNDS);
    InvShiftRows(state);
    InvSubBytes(state);

    // 9 rounds in total
    for (int i = AES_ROUNDS - 1; i >= 1; i--)
    {
        // Add round key
        AddRoundKey(state, roundKeys, i);

        // Mix columns
        InvMixColumns(state);

        // Shift rows
        InvShiftRows(state);

        // Subytes
        InvSubBytes(state);
    }

    // Add round key from round 0 - Inital Round
    AddRoundKey(state, roundKeys, 0);
}

// ---------------------------------------------------------------------------
// IncrementCounter - Increment the final 32 bits of the CTR counter block in big-endian order.
// Input:
//   counter - writable 16-byte block: 12-byte nonce and 4-byte counter.
//   Numeric counter range: 0x00000000-0xFFFFFFFF.
// Output:
//   counter - incremented modulo 2^32; nonce remains unchanged.
//   Return: none (void). Full counter wraparound is not reported.
// ---------------------------------------------------------------------------

// AES-CTR CounterMode Part
// We use CTR mode to ensure that if we have 2 same blocks of plaintext it will output different result
// Why it works? because in CTR mode we encrypt the counter (the counter is incremented with every next block) 
// and not the data then we XOR it with the input data

// Header: [ 12 bytes NONCE ][ 4 bytes COUNTER ]
void IncrementCounter(uint8_t* counter)
{
    // Increment only the last 32 bits
    for (int i = AES_BLOCK_SIZE - 1; i >= 12; i--)
    {
        counter[i]++;

        // Stop if there was no overflow
        if (counter[i] != 0)
        {
            break;
        }
    }
}

// ---------------------------------------------------------------------------
// CryptCTR - Encrypt or decrypt a data buffer in-place using AES-128 in CTR mode.
// Input:
//   data - writable buffer of at least dataSize bytes; bytes 0x00-0xFF.
//   dataSize - number of bytes to process, including zero.
//   roundKeys - readable 176-byte expanded key buffer.
//   initialCounter - readable 16-byte block: 96-bit nonce and 32-bit big-endian counter.
//   Preconditions: buffers must not overlap; if c is the initial counter,
//   dataSize must not exceed (2^32 - c) * 16 bytes or the actual buffer size.
//   Counter blocks must not be reused to encrypt different data with the same key.
// Output:
//   data - encrypted/decrypted in-place; length unchanged.
//   roundKeys and initialCounter remain unchanged.
//   Return: none (void). No authentication or overflow check is performed.
// ---------------------------------------------------------------------------
void CryptCTR(uint8_t* data, const size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter)
{
    uint8_t counter[AES_BLOCK_SIZE];
    uint8_t keyStream[AES_BLOCK_SIZE];

    // Copy initial counter
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        counter[i] = initialCounter[i];
    }

    // Process all data in 16-byte blocks
    for (size_t offset = 0; offset < dataSize; offset += AES_BLOCK_SIZE)
    {
        // Copy counter to keystream buffer
        for (int i = 0; i < AES_BLOCK_SIZE; i++)
        {
            keyStream[i] = counter[i];
        }

        // Encrypt counter to generate keystream
        Cipher(keyStream, roundKeys);

        // Handle the last block if it contains less than 16 bytes
        size_t remainingBytes = dataSize - offset;
        size_t bytesToProcess = remainingBytes < AES_BLOCK_SIZE ? remainingBytes : AES_BLOCK_SIZE;

        // XOR data with keystream directly in the input buffer
        for (size_t i = 0; i < bytesToProcess; i++)
        {
            data[offset + i] ^= keyStream[i];
        }

        // Increment counter for the next block
        if (remainingBytes > AES_BLOCK_SIZE)
        {
            IncrementCounter(counter);
        }
    }
}