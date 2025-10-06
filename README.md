# Old Phone Keypad Program (C#)

## Overview

This program simulates the behaviour of an old mobile phone keypad. The program interprets the input sequences from user and converts them into text.

- Numbers mapped into letters (e.g. `2 → A`, `22 → B`, `222 → C`).
- A **space** seperate consecutive letters typed from the same key.
- Use the `*` as **backspace** which removes the previous character.
- Use `#` as **send** which will always be included at the end of every input.

## Features

- Supports old phone keypad inputs (convert numbers to characters)
- Handles multiple presses by cycling through the letters
- Allows backspace by using (\*) and send by using (#)
- Ignores spaces for typing consecutive letters

## Implementation Details

This program is written in C#. The core logic is inside OldPhonePad() method which accepts user input as string.

### Character Mapping

| Key | Value      |
| --- | ---------- |
| 2   | A, B, C    |
| 3   | D, E, F    |
| 4   | G, H, I    |
| 5   | J, K, L    |
| 6   | M, N, O    |
| 7   | P, Q, R, S |
| 8   | T, U, V    |
| 9   | W, X, Y, Z |

### Input processing steps

1. Validate whether the input is null or empty.
2. Remove the last character (#) which represents send.
3. Define **_count_** to know the number of press on the key and **_lastKey_** to know whether it is repeated key.
4. Process each group:
   - If there is (\*) which represents backspace we will reset the count and lastKey.
   - If there is **_space_** which represents brake we will turn it into character and rest the count and lastKey for the next upcoming keys.
   - Check the input contain in the keyPad dictionary: firstly we will see whether it's repetitive key to know the correct character.
   - If it is repetitive key, we will just increase the count. Else we will turn it into character and update the count and lastkey respectively.
5. - The `GetCharacter` method takes a number key and the number of presses, looks up the corresponding letters from the keypad dictionary, and returns the correct character using modulo indexing.

### Testing

- Implemented unit test by using "xUnit"
- Test cases cover:
  1. Normal sequences (`4433555 555666# → HELLO`)
  2. Sequences with backspace (`227*# → B`)
  3. Empty and null input handling

### Usage

```bash
### Build and Run the Program
dotnet build
dotnet run --project OldPhonePadProgram

### Run unit test
dotnet test
```

### Technology Used

- C# .Net 9
- xUnit v2.9.3
- Microsoft.NET.Test.Sdk v18.0.0
- xunit.runner.visualstudio 3.1.5
