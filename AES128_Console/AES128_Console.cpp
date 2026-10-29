#include <iostream>
#include <vector>

// Constans
const int AES_BLOCK_SIZE = 16;
const int AES_KEY_SIZE = 16;
const int AES_ROUNDS = 10;
const int ROUND_KEYS_SIZE = 176;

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


// Test data
const std::vector<uint8_t> TEST_KEY = {
    0x2b, 0x7e, 0x15, 0x16, 
    0x28, 0xae, 0xd2, 0xa6, 
    0xab, 0xf7, 0x15, 0x88, 
    0x09, 0xcf, 0x4f, 0x3c
};

const uint8_t TEST_PLAINTEXT[16] = {
    0x32, 0x43, 0xf6, 0xa8,
    0x88, 0x5a, 0x30, 0x8d,
    0x31, 0x31, 0x98, 0xa2,
    0xe0, 0x37, 0x07, 0x34
};

const std::vector<uint8_t> EXPECTED_CIPHERTEXT = {
    0x39, 0x25, 0x84, 0x1d,
    0x02, 0xdc, 0x09, 0xfb,
    0xdc, 0x11, 0x85, 0x97,
    0x19, 0x6a, 0x0b, 0x32
};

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

    while(currentWord < 44)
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
            // Calculate current RCon Index - every 4 worth we start next round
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

void AddRoundKey(uint8_t* state, const uint8_t* roundKeys, const int round)
{
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        state[i] ^= roundKeys[round * AES_BLOCK_SIZE + i];
    }
}

void SubBytes(uint8_t* state)
{
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        state[i] = S_BOX[state[i]];
    }
}

void ShiftRows(uint8_t* state)
{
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

// To handle mulitplication by 3 we can re-use the multiply by 2 function
// Example: 3*a=(2 + 1)a= 2a + a but in Galios Field 2^8 we treat adding as XOR so
// 2a XOR a
uint8_t MultiplyBy3(const uint8_t value)
{
    return MultiplyBy2(value) ^ value;
}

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

void Cipher(const uint8_t* in, uint8_t* out, const uint8_t* roundKeys)
{
    // In future we do encryption in-place
    // Copy original dataIn so we won't override it for now
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        out[i] = in[i];
    }

    // Add round key for round 0 - Inital Round
    AddRoundKey(out, roundKeys, 0);

    // 9 rounds in total
    for (int i = 1; i < AES_ROUNDS; i++)
    {
        // Subytes
        SubBytes(out);

        // Shift rows
        ShiftRows(out);

        // Mix columns
        MixColumns(out);

        // Add round key
        AddRoundKey(out, roundKeys, i);
    }
    
    // 10th round - the special one in which we skip the mix columns stage
    SubBytes(out);
    ShiftRows(out);
    AddRoundKey(out, roundKeys, AES_ROUNDS);
}

int main()
{
    uint8_t roundKeys[ROUND_KEYS_SIZE];
    KeyExpansion(TEST_KEY.data(), roundKeys);

    uint8_t result[AES_BLOCK_SIZE];

    Cipher(TEST_PLAINTEXT, result, roundKeys);

    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        printf("%02X ", result[i]);

        if ((i + 1) % 4 == 0)
        {
            printf("\n");
        }
    }
}