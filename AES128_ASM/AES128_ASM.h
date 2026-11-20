#pragma once

#include <cstdint>

extern "C"
{
    __declspec(dllimport) void ASM_Cipher(uint8_t* state, const uint8_t* roundKeys);
    __declspec(dllimport) void ASM_CryptCTR(uint8_t* data, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter);
    __declspec(dllimport) void ASM_AESNI_Cipher(uint8_t* state, const uint8_t* roundKeys);
    __declspec(dllimport) void ASM_AESNI_CryptCTR(uint8_t* data, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter);
}