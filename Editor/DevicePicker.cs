using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Anywhere.DeviceSimulator
{
    // Unity 6 exposes no public device picker API. Only intercept a click if
    // the original device list and its selection property are both available.
    [InitializeOnLoad]
    internal static class DevicePicker
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Folder = "Packages/com.anywhere.device-simulator.devices/Editor/Devices/";
        private static readonly Type WindowType = Type.GetType(
            "UnityEditor.DeviceSimulation.SimulatorWindow, UnityEditor.DeviceSimulatorModule");
        private static readonly FieldInfo Main = WindowType?.GetField("m_Main", Instance);
        private static readonly PropertyInfo Devices = Main?.FieldType.GetProperty("devices", Instance);
        private static readonly PropertyInfo Index = Main?.FieldType.GetProperty("deviceIndex", Instance);

        private static readonly string[][] Groups =
        {
            new[] { "iPhone SE 3", "iPhone 13 mini", "iPhone 13 Pro", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 16 Pro Max" },
            new[] { "iPad Pro 13″ M5" },
            new[] { "Galaxy A56", "Galaxy S25 Ultra", "Pixel 8" }
        };

        private static readonly ConditionalWeakTable<VisualElement, EditorWindow> Attached = new();
        private static EditorWindow lastWindow;
        private static double nextScan;

        static DevicePicker()
        {
            if (Devices == null || Index?.CanWrite != true || Index.PropertyType != typeof(int))
                return;

            EditorApplication.update += Attach;
        }

        private static void AttachOpenWindows()
        {
            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll(WindowType))
                AttachWindow(window);
        }

        private static void Attach()
        {
            // A restored Simulator can appear after the first editor update
            // without receiving a focus or pointer event.
            if (EditorApplication.timeSinceStartup >= nextScan)
            {
                nextScan = EditorApplication.timeSinceStartup + 2;
                AttachOpenWindows();
            }

            var window = EditorWindow.mouseOverWindow ?? EditorWindow.focusedWindow;
            if (window == lastWindow)
                return;

            lastWindow = window;
            if (window == null || window.GetType() != WindowType)
                return;

            AttachWindow(window);
        }

        private static void AttachWindow(EditorWindow window)
        {
            var root = window.rootVisualElement;
            // Unity rebuilds the preview after a domain reload. The rectangular
            // screen behind the frame needs a matching matte at its corners.
            var preview = root.Q("preview-panel");
            if (preview != null && preview.style.backgroundColor.keyword == StyleKeyword.Null)
                preview.style.backgroundColor = (Color)new Color32(56, 56, 56, 255);

            if (Attached.TryGetValue(root, out _))
                return;
            Attached.Add(root, window);
            Register(window, root);
        }

        private static void Register(EditorWindow window, VisualElement root)
        {
            root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0 || !(evt.target is VisualElement target))
                    return;
                var picker = root.Q("device-list-menu");
                if (picker == null || (picker != target && !picker.Contains(target)))
                    return;

                var menu = BuildMenu(window);
                if (menu == null)
                    return;

                evt.StopImmediatePropagation();
                menu.DropDown(picker.worldBound);
            }, TrickleDown.TrickleDown);
        }

        private static GenericMenu BuildMenu(EditorWindow window)
        {
            var main = Main.GetValue(window);
            if (main == null || !(Devices.GetValue(main) is UnityEngine.Object[] devices))
                return null;

            var indices = new Dictionary<string, int>();
            for (int i = 0; i < devices.Length; i++)
            {
                var asset = devices[i];
                if (asset == null || !AssetDatabase.GetAssetPath(asset).StartsWith(Folder, StringComparison.Ordinal))
                    continue;
                using var info = new SerializedObject(asset);
                var name = info.FindProperty("deviceInfo.friendlyName")?.stringValue;
                if (!string.IsNullOrEmpty(name))
                    indices[name] = i;
            }

            var menu = new GenericMenu();
            foreach (var group in Groups)
            {
                bool first = true;
                foreach (var name in group)
                {
                    if (!indices.TryGetValue(name, out var i))
                        continue;
                    if (first && menu.GetItemCount() > 0)
                        menu.AddSeparator("");
                    first = false;
                    var asset = devices[i];
                    menu.AddItem(new GUIContent(name), i == (int)Index.GetValue(main), () =>
                    {
                        if (!window || Main.GetValue(window) != main ||
                            !(Devices.GetValue(main) is UnityEngine.Object[] current))
                            return;
                        int selected = Array.IndexOf(current, asset);
                        if (selected >= 0 && selected != (int)Index.GetValue(main))
                            Index.SetValue(main, selected);
                    });
                }
            }
            return menu.GetItemCount() > 0 ? menu : null;
        }
    }
}
