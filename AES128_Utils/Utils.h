#pragma once
#include "Constants.h"
#include <iostream>
#include <filesystem>
#include <fstream>
#define NOMINMAX
#include <Windows.h>
#include <bcrypt.h>
#include <thread>
#pragma comment(lib, "Bcrypt.lib")

inline bool GenerateInitialCounter(uint8_t* initialCounter, int AES_BLOCK_SIZE)
{
    // Generate random 96-bit nonce (12 bytes)
    NTSTATUS status = BCryptGenRandom(nullptr, initialCounter, 12, BCRYPT_USE_SYSTEM_PREFERRED_RNG);

    if (status != 0)
    {
        return false;
    }

    // Set initial 32-bit counter to zero
    for (int i = 12; i < AES_BLOCK_SIZE; i++)
    {
        initialCounter[i] = 0;
    }

    return true;
}

inline bool ReadFile(const std::string& filePath, std::vector<uint8_t>& data)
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

inline bool WriteFile(const std::string& filePath, const std::vector<uint8_t>& data)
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

using CryptCTRFunction = void (*)(uint8_t*, size_t, const uint8_t*, const uint8_t*);

inline void AddToCounter(const uint8_t* initialCounter, uint8_t* result, uint64_t blockOffset)
{
    std::memcpy(result, initialCounter, 16);

    uint32_t counter;
    std::memcpy(&counter, result + 12, sizeof(counter));

    counter = _byteswap_ulong(counter);

    if (blockOffset > UINT32_MAX - counter)
    {
        throw std::overflow_error("AES-CTR counter overflow.");
    }

    counter += static_cast<uint32_t>(blockOffset);
    counter = _byteswap_ulong(counter);

    std::memcpy(result + 12, &counter, sizeof(counter));
}

inline void CryptCTRParallel(uint8_t* data, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter, unsigned int threadCount, CryptCTRFunction cryptFunction)
{
    bool ok = true;

    if (threadCount == 0 || threadCount > 64)
    {
        ok = false;
        std::cout << "Thread count must be between 1 and 64." << std::endl;
    }

    if (cryptFunction == nullptr || roundKeys == nullptr || initialCounter == nullptr || (dataSize > 0 && data == nullptr))
    {
        ok = false;
        std::cout << "Invalid AES-CTR arguments." << std::endl;
    }

    if (dataSize == 0)
    {
        ok = false;
        std::cout << "Invalid AES-CTR arguments." << std::endl;
    }

    if (!ok)
        return;

    // Calculate the number of AES blocks (round up)
    size_t blockCount = dataSize / AES_BLOCK_SIZE + (dataSize % AES_BLOCK_SIZE != 0);

    // Get the counter (last 4 bytes of initialCounter)
    uint32_t initialValue;

    // We copy last 4 bytes
    std::memcpy(&initialValue, initialCounter + 12, sizeof(initialValue));

    // Next we "convert" Big-Endian value to LittleEndian value
    initialValue = _byteswap_ulong(initialValue);

    // We move 1 (as 64 bit value) and move it 32 bits left. 2^32 in short
    // This is our max possibilities of counter: 4,294,967,296
    uint64_t availableBlocks = (1ULL << 32) - initialValue;

    // If we have more blocks (for example file is larger than 64GB) we can't crypt it
    if (blockCount > availableBlocks)
    {
        throw std::overflow_error("AES-CTR counter range exceeded.");
    }

    // Protection against things like: we have chosen 16 threads but we have only 150 bytes
    // So we have like 150 bytes / 16 threads = 10 (blocks per thread)
    // So there is no point creating 16 threads, instead we create 10 threads each with 1 block
    threadCount = static_cast<unsigned int>(std::min<size_t>(threadCount, blockCount));

    std::vector<std::thread> threads;

    size_t blocksPerThread = blockCount / threadCount;
    size_t extraBlocks = blockCount % threadCount;
    size_t startBlock = 0;

    // Assign data blocks to each thread
    for (unsigned int i = 0; i < threadCount; i++)
    {
        // Divide blocks evenly between threads
        // If there are some extra blocks we append 1
        size_t threadBlocks = blocksPerThread + (i < extraBlocks ? 1 : 0);

        size_t offset = startBlock * 16;
        size_t chunkSize = std::min(dataSize - offset, threadBlocks * 16);

        // Prepare the starting counter for this thread
        uint8_t threadCounter[16];
        AddToCounter(initialCounter, threadCounter, startBlock);

        // Each thread encrypts its own part of the data
        threads.emplace_back([=]()
            {
                cryptFunction(data + offset, chunkSize, roundKeys, threadCounter);
            }
        );

        startBlock += threadBlocks;
    }

    // Wait for all threads to finish
    for (std::thread& thread : threads)
    {
        thread.join();
    }
}

inline double BenchmarkCryptCTRParallel(uint8_t* data, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter, unsigned int threadCount, CryptCTRFunction cryptFunction)
{
    auto start = std::chrono::steady_clock::now();

    CryptCTRParallel(data, dataSize, roundKeys, initialCounter, threadCount, cryptFunction);

    auto end = std::chrono::steady_clock::now();

    double elapsedTime = std::chrono::duration<double, std::milli>(end - start).count();

    return elapsedTime;
}

inline int Utils_IsAESNISupported()
{
    int cpuInfo[4] = {};

    __cpuid(cpuInfo, 1);

    return (cpuInfo[2] & (1 << 25)) != 0;
}