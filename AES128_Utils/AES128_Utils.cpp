#include "AES128_Utils.h"
#include "Utils.h"
#include "AES128.h"
#include "AES128_ASM.h"

int Utils_CryptCTRParallel(
    uint8_t* data,
    size_t dataSize,
    const uint8_t* roundKeys,
    const uint8_t* initialCounter,
    unsigned int threadCount,
    int implementation)
{
    CryptCTRFunction cryptFunction = nullptr;

    // Select encryption implementation
    switch (implementation)
    {
        case 0:
            cryptFunction = CryptCTR;
            break;

        case 1:
            cryptFunction = ASM_CryptCTR;
            break;

        case 2:
            cryptFunction = ASM_AESNI_CryptCTR;
            break;

        default:
            return 0;
    }

    // Validate arguments
    if (roundKeys == nullptr ||
        initialCounter == nullptr ||
        threadCount == 0 ||
        threadCount > 64 ||
        (dataSize > 0 && data == nullptr))
    {
        return 0;
    }

    if (dataSize == 0)
    {
        return 1;
    }

    try
    {
        CryptCTRParallel(
            data,
            dataSize,
            roundKeys,
            initialCounter,
            threadCount,
            cryptFunction
        );

        return 1;
    }
    catch (...)
    {
        return 0;
    }
}

int Utils_GenerateInitialCounter(uint8_t* initialCounter)
{
    if (initialCounter == nullptr)
    {
        return 0;
    }

    return GenerateInitialCounter(
        initialCounter,
        AES_BLOCK_SIZE
    ) ? 1 : 0;
}