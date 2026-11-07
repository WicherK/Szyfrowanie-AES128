#pragma once
#include <cstdint>  // uint8_t, uint64_t
#include <cstddef>  // size_t
#include <utility>  // swap

#ifdef AES128_CPP_EXPORTS
	#define AES128_API __declspec(dllexport)
#else
	#define AES128_API __declspec(dllimport)
#endif

// AES-128 Constants
constexpr int AES_BLOCK_SIZE = 16;
constexpr int AES_KEY_SIZE = 16;
constexpr int AES_ROUNDS = 10;
constexpr int ROUND_KEYS_SIZE = 176;
constexpr uint64_t MAX_CTR_BYTES = (1ULL << 32) * AES_BLOCK_SIZE; //2^32 * AES_BLOCK_SIZE = 64GB max file to encrypt

extern "C"
{
	// AES-128 Functions
	AES128_API void KeyExpansion(const uint8_t* key, uint8_t* roundKeys);

	AES128_API void Cipher(uint8_t* state, const uint8_t* roundKeys);

	AES128_API void InvCipher(uint8_t* state, const uint8_t* roundKeys);

	// AES-CTR
	AES128_API void CryptCTR(uint8_t* data, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter);
}