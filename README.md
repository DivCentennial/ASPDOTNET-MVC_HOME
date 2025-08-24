# ASPDOTNET-MVC_HOME



# Dept Model Setup

This guide explains how to create a simple `Dept` model in your ASP.NET (C#) project.

## 1️⃣ Create the Model

Follow these steps to add the `Dept` class:

1. **Right-click** on the `Models` folder in your project.
2. Click **Add** → **Class…**
3. Enter the name: `Dept.cs`
4. Replace the file content with:

namespace YourProjectName.Models
{
public class Dept
{
public int Department_ID { get; set; }
public string Department_Name { get; set; }
}
}
