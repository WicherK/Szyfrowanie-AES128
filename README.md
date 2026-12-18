# AES-128 File Encryption

A program for encrypting and decrypting files with the **AES-128** algorithm in **CTR** mode.
Project for the *Assembly Languages* course.

Encryption is implemented in two ways, so you can compare their speed:

- **C++** – a standard C++ implementation,
- **Assembly (x64)** – a custom MASM implementation, including a version that uses **AES-NI** instructions.

The desktop application (Windows Forms) lets you generate or import a key, choose a file,
encrypt or decrypt it, select the implementation and the number of threads, and see the execution time.

## Project structure

| Folder | Contents |
|---|---|
| `AES128_ASM` | Assembly DLL library (AES and AES-NI) |
| `AES128_CPP` | C++ DLL library |
| `AES128_Utils` | DLL library that ties both implementations together (multithreading, counter generation, AES-NI detection) |
| `AES128_GUI` | Desktop application (C#, Windows Forms) |
| `AES128_Console` | A simple console program originally created for early testing of the application as a sandbox (not needed) |

## Requirements

- Windows 64-bit
- **Visual Studio 2026** with two workloads:
  - *Desktop development with C++* (includes MASM)
  - *.NET desktop development*
- **.NET 10 SDK**

## How to build

1. Download the project and open the **`Szyfrowanie AES128.slnx`** file in Visual Studio.
2. At the top, select the **Release** configuration and the **x64** platform.
3. Click **Build → Build Solution** (or press `Ctrl + Shift + B`).

The compiled files (`.exe` and `.dll`) will be in the following folder:

```
bin\x64\Release\
```

All DLL libraries and applications are placed in the same folder, so the program will work right away.

## Running

- **Desktop application:** run `bin\x64\Release\AES128_GUI.exe`.

## Notes

- The project works on **x64** only – building for x86 will not work.
- The AES-NI implementation requires a processor that supports these instructions (practically any modern processor).