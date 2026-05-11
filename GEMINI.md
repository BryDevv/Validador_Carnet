# Validador de Carnet (UMES)

## Project Overview
This project is a Windows Forms application developed in C# for validating student IDs (carnet) and generating associated security codes (check digits). It provides a user interface for entering student names and IDs, validates the input according to specific rules, and maintains a history of processed entries.

### Main Technologies
- **Language:** C#
- **Framework:** .NET 10.0 (Windows)
- **UI:** Windows Forms
- **External Libraries:** [QRCoder](https://github.com/codebude/QRCoder) (version 1.8.0)

### Architecture
The application follows a simple monolithic Windows Forms structure:
- **`Program.cs`**: Entry point of the application.
- **`Form1.cs`**: Contains the main UI logic, validation rules, and history management.
- **`Historial.cs`**: A simple data model for history entries.
- **`Historial.txt`**: A local text file used for persisting data in a CSV-like format (`Nombre,Carnet`).

## Building and Running

### Prerequisites
- .NET 10.0 SDK or later.
- Windows Operating System (required for Windows Forms).

### Key Commands
- **Build:** `dotnet build`
- **Run:** `dotnet run`
- **Clean:** `dotnet clean`
- **Restore Dependencies:** `dotnet restore`

## Development Conventions

### ID Validation Logic
The application validates the ID (carnet) using the following criteria:
1. **Length:** Exactly 9 digits.
2. **Composition:** Only numeric characters.
3. **Year Validation:** The first 4 digits must represent a year between 1950 and the current year + 1.
4. **Check Digit Calculation:** 
   - A weight vector `{1, 2, 1, 2, 1, 2, 1, 2, 1}` is used.
   - Each digit of the 9-digit ID is multiplied by its corresponding weight.
   - The sum of these products is calculated.
   - The check digit `d` is calculated as `10 - (suma % 10) % 10`.
   - The final ID is the original 9 digits plus the check digit.

### UI Structure
- **Tab 1 (Agregar):** Interface for inputting student data and generating the new ID.
- **Tab 2 (Listado):** Displays a history of generated IDs in a `DataGridView`.

### Coding Style
- Identifiers for UI components and some logic methods are in Spanish (e.g., `ActualizarGrid`, `Guardar`, `correcto`, `calculo`).
- Namespace: `Validador_Carnet`.
- Error handling is primarily done via `MessageBox` and UI labels (`Novalido`).

## Future Considerations
- Although `QRCoder` is included as a package, its implementation for generating QR codes for the IDs is either pending or integrated into parts not yet fully explored.
- The persistence mechanism is currently a simple text file (`Historial.txt`); consider moving to a more robust storage if data volume grows.
