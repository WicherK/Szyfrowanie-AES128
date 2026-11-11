#include <iostream>
#include <vector>
#include "AES128_ASM.h"
#include "AES128.h"
#include "Utils.h"

// Test data
uint8_t state[16] =
{
    0x32, 0x43, 0xF6, 0xA8,
    0x88, 0x5A, 0x30, 0x8D,
    0x31, 0x31, 0x98, 0xA2,
    0xE0, 0x37, 0x07, 0x34
};

const std::vector<uint8_t> TEST_KEY = {
    0x2b, 0x7e, 0x15, 0x16, 
    0x28, 0xae, 0xd2, 0xa6, 
    0xab, 0xf7, 0x15, 0x88, 
    0x09, 0xcf, 0x4f, 0x3c
};

int main()
{
    // Generate initial counter
    uint8_t initialCounter[AES_BLOCK_SIZE];

    if (!GenerateInitialCounter(initialCounter, AES_BLOCK_SIZE))
    {
        std::cout << "Failed to generate initial counter!\n";
        return 1;
    }

    // Generate key and do the key expansion
    uint8_t roundKeys[ROUND_KEYS_SIZE];
    KeyExpansion(TEST_KEY.data(), roundKeys);


    /* CPP */
    // ENCRYPT
    // Read original file
    std::vector<uint8_t> fileData;

    if (!ReadFile("test.pdf", fileData))
    {
        std::cout << "Failed to read file!\n";
        return 1;
    }

    if (fileData.size() > MAX_CTR_BYTES)
    {
        std::cout << "File too large!\n";
        return 1;
    }

    std::vector<uint8_t> cppData = fileData;
    std::vector<uint8_t> asmData = fileData;

    // Encrypt using C++
    CryptCTR(
        cppData.data(),
        cppData.size(),
        roundKeys,
        initialCounter
    );

    // Encrypt using ASM
    ASM_CryptCTR(
        asmData.data(),
        asmData.size(),
        roundKeys,
        initialCounter
    );

    std::cout << "CPP == ASM: "
        << (cppData == asmData ? "YES" : "NO")
        << '\n';

    // Decrypt using ASM
    ASM_CryptCTR(
        asmData.data(),
        asmData.size(),
        roundKeys,
        initialCounter
    );

    std::cout << "Decryption correct: "
        << (asmData == fileData ? "YES" : "NO")
        << '\n';

    //// Encrypt file data
    //CryptCTR(fileData.data(), fileData.size(), roundKeys, initialCounter);

    //// Buffor for HEADER + ENCRYPTED CONTENT
    //std::vector<uint8_t> outputFile;

    //// Add initial counter (16-byte header) to the outputfile
    //for (int i = 0; i < AES_BLOCK_SIZE; i++)
    //{
    //    outputFile.push_back(initialCounter[i]);
    //}

    //// Append encrypted data to the outputfile
    //for (size_t i = 0; i < fileData.size(); i++)
    //{
    //    outputFile.push_back(fileData[i]);
    //}

    //// Save encrypted file with header
    //if (!WriteFile("test.enc", outputFile))
    //{
    //    std::cout << "Failed to save encrypted file!\n";
    //    return 1;
    //}

    //std::cout << "File encrypted successfully!\n";

    //// DECRYPT
    //// Read encrypted file
    //std::vector<uint8_t> encryptedFile;

    //if (!ReadFile("test.enc", encryptedFile))
    //{
    //    std::cout << "Failed to read encrypted file!\n";
    //    return 1;
    //}

    //if (fileData.size() > MAX_CTR_BYTES)
    //{
    //    std::cout << "File too large!\n";
    //    return 1;
    //}

    //// Check if header exists
    //if (encryptedFile.size() < AES_BLOCK_SIZE)
    //{
    //    std::cout << "Invalid encrypted file!\n";
    //    return 1;
    //}

    //// Read initial counter from first 16 bytes
    //uint8_t savedCounter[AES_BLOCK_SIZE];

    //for (int i = 0; i < AES_BLOCK_SIZE; i++)
    //{
    //    savedCounter[i] = encryptedFile[i];
    //}

    //// Calculate size of actual ciphertext
    //size_t encryptedSize = encryptedFile.size() - AES_BLOCK_SIZE;

    //// Decrypt only ciphertext, skipping the header
    //CryptCTR(encryptedFile.data() + AES_BLOCK_SIZE, encryptedSize, roundKeys, savedCounter);

    //// Save decrypted file
    //if (!WriteFile("test_decrypted.pdf", encryptedFile))
    //{
    //    std::cout << "Failed to save decrypted file!\n";
    //    return 1;
    //}

    //std::cout << "File decrypted successfully!\n";

    return 0;
}