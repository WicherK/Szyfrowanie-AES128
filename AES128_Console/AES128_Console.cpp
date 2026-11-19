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

    std::cout << "Wcisnij przycisk aby uruchomic benchmark pliku" << std::endl;
    std::cin.get();

    auto start = std::chrono::steady_clock::now();

    CryptCTRParallel(fileData.data(), fileData.size(), roundKeys, initialCounter, 4, CryptCTR);

    auto end = std::chrono::steady_clock::now();

    double elapsedTime = std::chrono::duration<double, std::milli>(end - start).count();

    std::cout << "Trwalo to: " << elapsedTime << "ms" << std::endl;

    return 0;
}