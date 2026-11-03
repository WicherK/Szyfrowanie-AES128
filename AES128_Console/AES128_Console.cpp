#include <iostream>
#include <vector>
#include <fstream>
#include <filesystem>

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


// Test data
const std::vector<uint8_t> TEST_KEY = {
    0x2b, 0x7e, 0x15, 0x16, 
    0x28, 0xae, 0xd2, 0xa6, 
    0xab, 0xf7, 0x15, 0x88, 
    0x09, 0xcf, 0x4f, 0x3c
};

const uint8_t TEST_PLAINTEXT[9] = {
    0x32, 0x43, 0xf6, 0xa8,
    0x88, 0x5a, 0x30, 0x8d,
    0x31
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

void InvSubBytes(uint8_t* state)
{
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        state[i] = INV_S_BOX[state[i]];
    }
}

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

void InvCipher(const uint8_t* in, uint8_t* out, const uint8_t* roundKeys)
{
    // In future we do encryption in-place
    // Copy original dataIn so we won't override it for now
    for (int i = 0; i < AES_BLOCK_SIZE; i++)
    {
        out[i] = in[i];
    }

    // 10th round - the special one in which we skip the mix columns stage
    AddRoundKey(out, roundKeys, AES_ROUNDS);
    InvShiftRows(out);
    InvSubBytes(out);

    // 9 rounds in total
    for (int i = AES_ROUNDS - 1; i >= 1; i--)
    {
        // Add round key
        AddRoundKey(out, roundKeys, i);

        // Mix columns
        InvMixColumns(out);

        // Shift rows
        InvShiftRows(out);

        // Subytes
        InvSubBytes(out);  
    }

    // Add round key from round 0 - Inital Round
    AddRoundKey(out, roundKeys, 0);
}

// AES-CTR CounterMode Part
// We use CTR mode to ensure that if we have 2 same blocks of plaintext it will output different result
// Why it works? because in CTR mode we encrypt the counter (the counter is incremented with every next block) 
// and not the data then we XOR it with the input data
// AES-CTR Test
uint8_t initialCounter[AES_BLOCK_SIZE] =
{
    0x00, 0x01, 0x02, 0x03,
    0x04, 0x05, 0x06, 0x07,
    0x08, 0x09, 0x0A, 0x0B,
    0x0C, 0x0D, 0x0E, 0x0F
};

void IncrementCounter(uint8_t* counter)
{
    // Increment 128-bit big-endian counter
    for (int i = AES_BLOCK_SIZE - 1; i >= 0; i--)
    {
        counter[i]++;

        // Stop if there was no overflow
        if (counter[i] != 0)
        {
            break;
        }
    }
}

void CryptCTR(const uint8_t* in, uint8_t* out, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter)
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
        // Encrypt the counter to generate keystream
        Cipher(counter, keyStream, roundKeys);

        // XOR input data with generated keystream
        // Handle the last block if it contains less than 16 bytes
        size_t remainingBytes = dataSize - offset;
        size_t bytesToProcess = remainingBytes < AES_BLOCK_SIZE ? remainingBytes : AES_BLOCK_SIZE;

        for (size_t i = 0; i < bytesToProcess; i++)
        {
            out[offset + i] = in[offset + i] ^ keyStream[i];
        }

        // Increment counter for the next block
        if (remainingBytes > AES_BLOCK_SIZE)
        {
            IncrementCounter(counter);
        }
    }
}

bool ReadFile(const std::string& filePath, std::vector<uint8_t>& data)
{
    // Open file in binary mode
    std::ifstream file(filePath, std::ios::binary);

    if (!file.is_open())
    {
        return false;
    }

    // Read all bytes from file
    data.assign(std::istreambuf_iterator<char>(file), std::istreambuf_iterator<char>());

    return !file.bad();
}

bool WriteFile(const std::string& filePath, const std::vector<uint8_t>& data)
{
    // Open file in binary mode
    std::ofstream file(filePath, std::ios::binary);

    if (!file.is_open())
    {
        return false;
    }

    // Write all bytes
    if (!data.empty())
    {
        file.write(reinterpret_cast<const char*>(data.data()), static_cast<std::streamsize>(data.size()));
    }

    file.close();

    return file.good();
}

int main()
{
    uint8_t roundKeys[ROUND_KEYS_SIZE];
    KeyExpansion(TEST_KEY.data(), roundKeys);

    // Read original file
    std::vector<uint8_t> fileData;

    if (!ReadFile("test.pdf", fileData))
    {
        std::cout << "Failed to read file!\n";
        return 1;
    }

    // Prepare output buffer
    std::vector<uint8_t> encrypted(fileData.size());

    // Encrypt file data
    CryptCTR(fileData.data(), encrypted.data(), fileData.size(), roundKeys, initialCounter);

    // Save encrypted file
    if (!WriteFile("test.enc", encrypted))
    {
        std::cout << "Failed to save encrypted file!\n";
        return 1;
    }

    std::cout << "File encrypted successfully!\n";

    // Prepare decrypted buffer
    std::vector<uint8_t> decrypted(encrypted.size());

    // Decrypt using the same CTR function
    CryptCTR(encrypted.data(), decrypted.data(), encrypted.size(), roundKeys, initialCounter);

    // Save decrypted file
    if (!WriteFile("test_decrypted.pdf", decrypted))
    {
        std::cout << "Failed to save decrypted file!\n";
        return 1;
    }

    std::cout << "File decrypted successfully!\n";

    return 0;
}