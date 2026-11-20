#pragma once

#include <cstdint>
#include <cstddef>

#ifdef AES128_UTILS_EXPORTS
#define AES128_UTILS_API __declspec(dllexport)
#else
#define AES128_UTILS_API __declspec(dllimport)
#endif

extern "C"
{
    AES128_UTILS_API int Utils_CryptCTRParallel(
        uint8_t* data,
        size_t dataSize,
        const uint8_t* roundKeys,
        const uint8_t* initialCounter,
        unsigned int threadCount,
        int implementation
    );

    AES128_UTILS_API int Utils_GenerateInitialCounter(
        uint8_t* initialCounter
    );
}