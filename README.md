# ConsultaCEP
# ConsultaCEP

System for ZIP code lookup with API integration.

## 📌 Overview  
This project allows users to search for addresses by entering a ZIP code (CEP - Postal Address Code) and retrieve the corresponding data through a public or private API.  
It was developed entirely in C#/.NET.

## 🚀 Features  
- User input for ZIP code (CEP).  
- Automatic query to a ZIP code API (e.g., ViaCEP, CEP Aberto, or another provider).  
- Display of returned data: street, neighborhood, city, state, etc.  
- Error handling (invalid ZIP, not found, or API failure).  
- Extensible for integration with other services (e.g., database, UI, etc.).

## 🛠️ Technologies Used  
- C#  
- .NET (version according to `ConsultaCEP.sln`)  
- ZIP/CEP lookup API (specify which one is used)  
- Other dependencies or libraries (if applicable)  

## 🧭 Project Structure  
- `ConsultaCEP/` – main project folder containing source files.  
- `ConsultaCEP.sln` – .NET solution file for compilation.  
- `.gitignore` – ignored configuration and temporary files.  
- `.gitattributes` – defines Git attributes (e.g., line endings).  
- `README.md` – this documentation file.

## 🔧 Installation & Execution  
1. Clone the repository:  
   ```bash
   git clone https://github.com/ArthurInacio289/ConsultaCEP.git
   ```  
2. Open the solution `ConsultaCEP.sln` in Visual Studio, VS Code, or Rider.  
3. Ensure that the required .NET SDK/runtime version is installed.  
4. Configure the API key (if required) in the configuration file or environment variables.  
5. Build and run the project.  
6. Enter a valid ZIP/CEP code in the application and wait for the result.

## 🧪 Usage Example  
- Input ZIP: `01001-000`  
- Expected Output:  
  ```
  Street: Praça da Sé
  Neighborhood: Sé
  City: São Paulo
  State: SP
  ```
- Error Handling: If ZIP is invalid or not found → show an appropriate message to the user.

## 🆕 Future Improvements  
- Support for multiple output formats (JSON, XML, CSV).  
- Graphical interface (WinForms, WPF, or Web) for user-friendly access.  
- Database persistence for search history.  
- Support for multiple ZIP providers with automatic fallback.  
- API versioning for multi-user or microservice environments.

## 👥 Contribution  
Contributions are welcome! Feel free to:  
- Fork the repository.  
- Create branches with new features or fixes.  
- Submit pull requests with improvements or corrections.  
- Open issues for bugs or feature suggestions.

## 📄 License  
This project is licensed under the **MIT License** (or other if specified). Include the corresponding `LICENSE` file.

## 📝 Author  
Developed by **Arthur Inácio**.  
GitHub profile: [ArthurInacio289](https://github.com/ArthurInacio289)
