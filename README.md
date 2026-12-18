# How to use the Filter Editor in WPF DataGrid

This example demonstrates how to enable the **Filter Editor** in the Syncfusion WPF DataGrid (`SfDataGrid`) to create and modify advanced filter conditions.

The sample includes:
- An **Enable Filter Editor** checkbox to show or hide the Filter Editor functionality.
- A **Panel position** selector to display the filter panel at the top, bottom, or hide it.
- A **Clear filters** button to remove applied filters.
- A filter panel that displays active conditions and provides access to the Filter Editor window.
- Initial filters for **Department = Engineering** and **Salary > 80000**, combined using **AND**.
- A **Windows11Dark** theme applied to the main window and explicitly to the separate Filter Editor window.

**Note:** An application-level theme can apply throughout the application, including the Filter Editor. When a theme is applied only to `MainWindow` using `SfSkinManager.SetTheme`, it does not automatically apply to the Filter Editor because the editor opens in a separate window. The sample handles `FilterEditorWindowLoaded`, retrieves the grid theme using `SfSkinManager.GetTheme`, and applies it to the Filter Editor window using `SfSkinManager.SetTheme`.

## Screenshots

The screenshots show the active filter panel and the Filter Editor window. Add the provided screenshots to the repository's `Assets` folder and update the paths below if the filenames differ.

![WPF DataGrid filter panel](Assets/WPF_FilterEditor_Demo_Filter_panel.png)

![WPF DataGrid Filter Editor window](Assets/WPF_FilterEditor_Demo_Filter_Editor_Window.png)

## Requirements

- Visual Studio 2022 or later with WPF/.NET desktop development support
- Windows
- A .NET 10 core and Syncfusion WPF DataGrid packages (see the project file for exact versions)
- Syncfusion SfSkinManager and Syncfusion Windows11Dark theme packages.

## How to run this example

1. Open the sample solution (`.sln`) in Visual Studio.
2. Restore the required NuGet packages.
3. Build and run the application.
4. Use the filter panel's edit filter button or filter action button in the column filter popup to open the Filter Editor and modify the conditions.

## Project structure

- `MainWindow.xaml` - defines the DataGrid, filter panel style, and filter controls.
- `MainWindow.xaml.cs` - generates and binds sample data, configures initial filters, handles panel controls, and applies the theme to the Filter Editor window.
- `Model.cs` - defines the employee model and generates sample records.
- `App.xaml` and `App.xaml.cs` - configure application startup and optional application-wide theming.
- `Assets/` - screenshots used in this README.

## Documentation

- [Syncfusion WPF DataGrid documentation](https://help.syncfusion.com/grid-sdk/wpf/data-grid/getting-started)
- [Syncfusion WPF DataGrid filtering documentation](https://help.syncfusion.com/grid-sdk/wpf/data-grid/filtering)
- [Syncfusion WPF DataGrid filtering editor documentation](https://help.syncfusion.com/grid-sdk/wpf/data-grid/filtereditor)
