#pragma once
#include <cstdint>  // uint8_t, uint64_t
#include <cstddef>  // size_t
#include <utility>  // swap

#ifdef AES128_CPP_EXPORTS
	#define AES128_API __declspec(dllexport)
#else
	#define AES128_API __declspec(dllimport)
#endif

extern "C"
{
	// AES-128 Functions
	AES128_API void KeyExpansion(const uint8_t* key, uint8_t* roundKeys);

	AES128_API void Cipher(uint8_t* state, const uint8_t* roundKeys);

	AES128_API void InvCipher(uint8_t* state, const uint8_t* roundKeys);

	// AES-CTR
	AES128_API void CryptCTR(uint8_t* data, size_t dataSize, const uint8_t* roundKeys, const uint8_t* initialCounter);
}