#pragma once
#include <cstdint>
// AES-128 Constants
constexpr int AES_BLOCK_SIZE = 16;
constexpr int AES_KEY_SIZE = 16;
constexpr int AES_ROUNDS = 10;
constexpr int ROUND_KEYS_SIZE = 176;
constexpr uint64_t MAX_CTR_BYTES = (1ULL << 32) * AES_BLOCK_SIZE; //2^32 * AES_BLOCK_SIZE = 64GB max file to encrypt