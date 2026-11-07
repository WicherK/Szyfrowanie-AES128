#pragma once
#include <filesystem>
#include <fstream>
#include <Windows.h>
#include <bcrypt.h>
#pragma comment(lib, "Bcrypt.lib")

bool GenerateInitialCounter(uint8_t* initialCounter, int AES_BLOCK_SIZE)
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