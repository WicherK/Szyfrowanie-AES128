#include <iostream>
#include <vector>
#include "AES128_ASM.h"
#include "AES128.h"
#include "Utils.h"
#include "Constants.h"

const std::vector<uint8_t> TEST_KEY = {
    0x2b, 0x7e, 0x15, 0x16, 
    0x28, 0xae, 0xd2, 0xa6, 
    0xab, 0xf7, 0x15, 0x88, 
    0x09, 0xcf, 0x4f, 0x3c
};

void TestParallelCTR(const std::vector<uint8_t>& fileData, const uint8_t* roundKeys, const uint8_t* initialCounter)
{
    std::vector<uint8_t> reference = fileData;

    // Generate reference ciphertext using one thread
    ASM_CryptCTR(reference.data(), reference.size(), roundKeys, initialCounter);

    for (unsigned int threadCount : { 1, 2, 4, 8, 16, 32, 64 })
    {
        std::vector<uint8_t> asmData = fileData;
        std::vector<uint8_t> cppData = fileData;

        // Parallel ASM encryption
        CryptCTRParallel(asmData.data(), asmData.size(), roundKeys, initialCounter, threadCount, ASM_CryptCTR);

        // Parallel C++ encryption
        CryptCTRParallel(cppData.data(), cppData.size(), roundKeys, initialCounter, threadCount, CryptCTR);

        bool asmCorrect = asmData == reference;
        bool cppCorrect = cppData == reference;

        // Parallel ASM decryption
        CryptCTRParallel(asmData.data(), asmData.size(), roundKeys, initialCounter, threadCount, ASM_CryptCTR);

        bool decryptionCorrect = asmData == fileData;

        std::cout
            << "Threads: " << threadCount
            << " | ASM: " << (asmCorrect ? "YES" : "NO")
            << " | CPP: " << (cppCorrect ? "YES" : "NO")
            << " | Decryption: " << (decryptionCorrect ? "YES" : "NO")
            << '\n';
    }
}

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

    std::vector<uint8_t> fileData;

    if (!ReadFile("test.pdf", fileData))
    { 
        std::cout << "Error reading file." << std::endl;
        return 1;
    }

    TestParallelCTR(fileData, roundKeys, initialCounter);

    return 0;
}