using Ers.Engine;
using ImGuiNET;

namespace Ers
{
    /// <summary>
    /// Widget that shows the hierarchy of a <see cref="ModelContainer"/> with all <see cref="Simulator"/>s and entities.
    /// </summary>
    public class ModelHierarchyWidget : IDisposable
    {
        /// <summary>
        /// Native pointer to the core instance.
        /// </summary>
        public IntPtr CorePtr;

        /// <summary>
        /// Creates a new <see cref="ModelHierarchyWidget"/> instance.
        /// </summary>
        public ModelHierarchyWidget() { CorePtr = ErsEngine.ERS_ModelHierarchyWidget_Create(); }

        /// <summary>
        /// Destroy the widget instance.
        /// </summary>
        public void Dispose()
        {
            if (CorePtr != IntPtr.Zero)
            {
                ErsEngine.ERS_ModelHierarchyWidget_Destroy(CorePtr);
                CorePtr = IntPtr.Zero;
            }
        }

        // clang-format off
        /// <summary>
        /// Show the window.
        /// </summary>
        /// <param name="modelContainer">The <see cref="ModelContainer"/> to show the hierarchy of.</param>
        /// <param name="selectedSimulator">The currently selected <see cref="Simulator"/>. Will be overwritten when another one is selected.</param>
        /// <param name="selectedEntitySimulator">The <see cref="Simulator"/> in which the selected entity lives. Will be overwritten when another entity is selected.</param>
        /// <param name="selectedEntity">The currently selected <see cref="Entity"/>. Will be overwritten when another one is selected.</param>
        /// <param name="selectedType">Indicator for the type that is currently selected.</param>
        /// <param name="name">The name for the window.</param>
        /// <param name="open">Whether the window is open.</param>
        /// <param name="flags">Any <see cref="ImGuiWindowFlags"/> for the window.</param>
        /// <returns>True when something is selected, otherwise false.</returns>
        // clang-format on
        public bool Window(
            ModelContainer modelContainer,
            ref Simulator selectedSimulator,
            ref Simulator selectedEntitySimulator,
            ref Entity selectedEntity,
            ref SelectedType selectedType,
            string name,
            ref bool open,
            ImGuiWindowFlags flags = ImGuiWindowFlags.MenuBar)
        {
            unsafe
            {
                fixed(byte* utf8Name = name.ToUtf8NullTerminated()) fixed(Simulator* simulator = &selectedSimulator)
                    fixed(Simulator* entitySimulator = &selectedEntitySimulator) fixed(Entity* entity = &selectedEntity)
                        fixed(SelectedType* type = &selectedType) fixed(bool* openPtr = &open)
                {
                    return ErsEngine.ERS_ModelHierarchyWidget_Window(
                        CorePtr, modelContainer.CorePtr, simulator != null ? (void**)&simulator->CorePtr : null,
                        entitySimulator != null ? (void**)&entitySimulator->CorePtr : null, entity, (byte*)type, utf8Name, openPtr,
                        (int)flags);
                }
            }
        }

        // clang-format off
        /// <summary>
        /// Show the window.
        /// </summary>
        /// <param name="modelContainer">The <see cref="ModelContainer"/> to show the hierarchy of.</param>
        /// <param name="selectedSimulator">The currently selected <see cref="Simulator"/>. Will be overwritten when another one is selected.</param>
        /// <param name="selectedEntitySimulator">The <see cref="Simulator"/> in which the selected entity lives. Will be overwritten when another entity is selected.</param>
        /// <param name="selectedEntity">The currently selected <see cref="Entity"/>. Will be overwritten when another one is selected.</param>
        /// <param name="selectedType">Indicator for the type that is currently selected.</param>
        /// <param name="name">The name for the window.</param>
        /// <param name="flags">Any <see cref="ImGuiWindowFlags"/> for the window.</param>
        /// <returns>True when something is selected, otherwise false.</returns>
        // clang-format on
        public bool Window(
            ModelContainer modelContainer,
            ref Simulator selectedSimulator,
            ref Simulator selectedEntitySimulator,
            ref Entity selectedEntity,
            ref SelectedType selectedType,
            string name,
            ImGuiWindowFlags flags = ImGuiWindowFlags.MenuBar)
        {
            unsafe
            {
                fixed(byte* utf8Name = name.ToUtf8NullTerminated()) fixed(Simulator* simulator = &selectedSimulator)
                    fixed(Simulator* entitySimulator = &selectedEntitySimulator) fixed(Entity* entity = &selectedEntity)
                        fixed(SelectedType* type = &selectedType)
                {
                    return ErsEngine.ERS_ModelHierarchyWidget_Window(
                        CorePtr, modelContainer.CorePtr, simulator != null ? (void**)&simulator->CorePtr : null,
                        entitySimulator != null ? (void**)&entitySimulator->CorePtr : null, entity, (byte*)type, utf8Name,
                        (bool*)IntPtr.Zero, (int)flags);
                }
            }
        }

        /// <summary>
        /// Show the window without selectable nodes.
        /// </summary>
        /// <param name="modelContainer">The <see cref="ModelContainer"/> to show the hierarchy of.</param>
        /// <param name="name">The name for the window.</param>
        /// <param name="open">Whether the window is open.</param>
        /// <param name="flags">Any <see cref="ImGuiWindowFlags"/> for the window.</param>
        public void Window(ModelContainer modelContainer, string name, ref bool open, ImGuiWindowFlags flags = ImGuiWindowFlags.MenuBar)
        {
            Simulator selectedSimulator       = default;
            Simulator selectedEntitySimulator = default;
            Entity selectedEntity             = default;
            SelectedType selectedType         = default;
            Window(
                modelContainer, ref selectedSimulator, ref selectedEntitySimulator, ref selectedEntity, ref selectedType, name, ref open,
                flags);
        }

        /// <summary>
        /// Show the window without selectable nodes.
        /// </summary>
        /// <param name="modelContainer">The <see cref="ModelContainer"/> to show the hierarchy of.</param>
        /// <param name="name">The name for the window.</param>
        public void Window(ModelContainer modelContainer, string name)
        {
            Simulator selectedSimulator       = default;
            Simulator selectedEntitySimulator = default;
            Entity selectedEntity             = default;
            SelectedType selectedType         = default;
            Window(modelContainer, ref selectedSimulator, ref selectedEntitySimulator, ref selectedEntity, ref selectedType, name);
        }

        // clang-format off
        /// <summary>
        /// Show the widget.
        /// </summary>
        /// <param name="modelContainer">The <see cref="ModelContainer"/> to show the hierarchy of.</param>
        /// <param name="treeNodeFlags">Any <see cref="ImGuiTreeNodeFlags"/> to apply to all nodes of the hierarchy.</param>
        /// <param name="selectedSimulator">The currently selected <see cref="Simulator"/>. Will be overwritten when another one is selected.</param>
        /// <param name="selectedEntitySimulator">The <see cref="Simulator"/> in which the selected entity lives. Will be overwritten when another entity is selected.</param>
        /// <param name="selectedEntity">The currently selected <see cref="Entity"/>. Will be overwritten when another one is selected.</param>
        /// <param name="selectedType">Indicator for the type that is currently selected.</param>
        /// <returns>True when something is selected, otherwise false.</returns>
        // clang-format on
        public static bool Widget(
            ModelContainer modelContainer,
            ImGuiTreeNodeFlags treeNodeFlags,
            ref Simulator selectedSimulator,
            ref Simulator selectedEntitySimulator,
            ref Entity selectedEntity,
            ref SelectedType selectedType)
        {
            unsafe
            {
                fixed(Simulator* simulator = &selectedSimulator) fixed(Simulator* entitySimulator = &selectedEntitySimulator)
                    fixed(Entity* entity = &selectedEntity) fixed(SelectedType* type = &selectedType)
                {
                    return ErsEngine.ERS_ModelHierarchyWidget_Widget(
                        modelContainer.CorePtr, (int)treeNodeFlags, simulator != null ? (void**)&simulator->CorePtr : null,
                        entitySimulator != null ? (void**)&entitySimulator->CorePtr : null, entity, (byte*)type);
                }
            }
        }

        /// <summary>
        /// Show the widget without selectable nodes.
        /// </summary>
        /// <param name="modelContainer">The <see cref="ModelContainer"/> to show the hierarchy of.</param>
        /// <param name="treeNodeFlags">Any <see cref="ImGuiTreeNodeFlags"/> to apply to all nodes of the hierarchy.</param>
        public static void Widget(ModelContainer modelContainer, ImGuiTreeNodeFlags treeNodeFlags = ImGuiTreeNodeFlags.None)
        {
            Simulator selectedSimulator       = default;
            Simulator selectedEntitySimulator = default;
            Entity selectedEntity             = default;
            SelectedType selectedType         = default;
            Widget(modelContainer, treeNodeFlags, ref selectedSimulator, ref selectedEntitySimulator, ref selectedEntity, ref selectedType);
        }
    }
}
