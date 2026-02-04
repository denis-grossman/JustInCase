# Just In Case - Text Case Converter

A powerful Windows Forms utility for converting text between various programming naming conventions, text formatting styles, and performing text cleanup operations.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2+-blue)
![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)
![License](https://img.shields.io/badge/License-MIT-green)

## 📸 Screenshot

![Just In Case Screenshot](screenshot.png)

## ✨ Features

### 🔤 Programming Variable Cases
Convert text to common programming naming conventions:

| Button | Output Example | Description |
|--------|----------------|-------------|
| **camelCase** | `myVariableName` | First word lowercase, subsequent words capitalized |
| **PascalCase** | `MyVariableName` | All words capitalized |
| **snake_case** | `my_variable_name` | Lowercase with underscores |
| **kebab-case** | `my-variable-name` | Lowercase with hyphens |
| **flatcase** | `myvariablename` | All lowercase, no separators |
| **CONSTANT_CASE** | `MY_VARIABLE_NAME` | Uppercase with underscores |
| **dot.case** | `my.variable.name` | Lowercase with dots |

### 📝 Text Formatting
Apply common text transformations:

| Button | Output Example | Description |
|--------|----------------|-------------|
| **UPPER** | `HELLO WORLD` | All uppercase |
| **lower** | `hello world` | All lowercase |
| **Title Case** | `Hello World` | Capitalize first letter of each word |
| **Sentence** | `Hello world. This is text.` | Capitalize first letter of each sentence |
| **aLtErNaTe** | `hElLo WoRlD` | Alternating case |
| **iNVERSE** | `hELLO wORLD` | Swap uppercase and lowercase |

### 🧹 Cleanup Operations
Remove unwanted characters from text:

| Button | Action |
|--------|--------|
| **Punctuation** | Remove all punctuation marks |
| **Special Chars** | Remove special characters (keep alphanumeric) |
| **Line Breaks** | Remove line breaks, merge into single line |
| **Spaces** | Remove all spaces and tabs |
| **Digits** | Remove all numeric digits (0-9) |
| **Text** | Remove all letters (keep only digits) |

### ⚡ Additional Features

- **↶ Undo / ↷ Redo** - Full undo/redo history with counter display
- **Swap ⇄** - Swap input and output text with one click
- **Copy** - Copy output to clipboard
- **Clear** - Clear both input and output fields
- **Top: ON/OFF** - Pin window on top of other windows
- **Auto-Switch** - Automatically switch source to output after each conversion
- **Source Selection** - Choose input or output as source for chained transformations

## 🚀 Getting Started

### Prerequisites

- Windows 7 or later
- .NET Framework 4.7.2 or later

### Installation

#### Option 1: Download Release
1. Download the latest release from the [Releases](../../releases) page
2. Extract the ZIP file
3. Run `TextCaseConverter.exe`

#### Option 2: Build from Source
1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/TextCaseConverter.git
