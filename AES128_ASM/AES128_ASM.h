#pragma once

#include <cstdint>

extern "C"
{
    __declspec(dllimport) void ASM_Cipher(uint8_t* state, const uint8_t* roundKeys);
}