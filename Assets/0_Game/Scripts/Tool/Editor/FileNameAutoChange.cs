using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
public class FileNameAutoChange : EditorWindow
{
    private DefaultAsset _selectedFolder;
    private string _folderPath;
    private string _currentPrefix;
    private string _currentBackfix;
    private string _newPrefix;
    private string _newBackfix;
    private string _statusMessage;
    private MessageType _statusType = MessageType.Info;

    [MenuItem("Tools/File Name Auto Change")]
    private static void ShowWindow()
    {
        GetWindow<FileNameAutoChange>("File Name Auto Change");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Folder Selection", EditorStyles.boldLabel);
        _selectedFolder = EditorGUILayout.ObjectField("Folder", _selectedFolder, typeof(DefaultAsset), false) as DefaultAsset;
        _folderPath = EditorGUILayout.TextField("Or Path", _folderPath);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Current Pattern", EditorStyles.boldLabel);
        _currentPrefix = EditorGUILayout.TextField("Prefix", _currentPrefix);
        _currentBackfix = EditorGUILayout.TextField("Backfix", _currentBackfix);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("New Pattern", EditorStyles.boldLabel);
        _newPrefix = EditorGUILayout.TextField("Prefix", _newPrefix);
        _newBackfix = EditorGUILayout.TextField("Backfix", _newBackfix);
        EditorGUILayout.Space();
        if (GUILayout.Button("Rename Files"))
        {
            PerformRename();
        }
        if (!string.IsNullOrEmpty(_statusMessage))
        {
            EditorGUILayout.HelpBox(_statusMessage, _statusType);
        }
    }

    private void PerformRename()
    {
        if (!TryResolveFolder(out string folderAssetPath, out string folderAbsolutePath))
        {
            _statusMessage = "Select or enter a valid folder inside the project.";
            _statusType = MessageType.Error;
            return;
        }
        List<RenameEntry> entries = CollectEntries(folderAssetPath, folderAbsolutePath);
        if (entries.Count == 0)
        {
            _statusMessage = "No files match the current pattern.";
            _statusType = MessageType.Warning;
            return;
        }
        ConfigureTargets(entries);
        if (!ValidateTargets(entries, folderAbsolutePath))
        {
            return;
        }
        if (!RenameToTemporary(entries, folderAssetPath, folderAbsolutePath))
        {
            return;
        }
        if (!RenameToFinal(entries))
        {
            return;
        }
        AssetDatabase.Refresh();
        _statusMessage = $"Renamed {entries.Count} files.";
        _statusType = MessageType.Info;
        _selectedFolder = null;
        _folderPath = string.Empty;
    }

    private bool TryResolveFolder(out string assetFolderPath, out string absoluteFolderPath)
    {
        assetFolderPath = string.Empty;
        absoluteFolderPath = string.Empty;
        string candidate = string.Empty;
        if (_selectedFolder)
        {
            candidate = AssetDatabase.GetAssetPath(_selectedFolder);
        }
        else if (!string.IsNullOrWhiteSpace(_folderPath))
        {
            candidate = _folderPath.Replace('\\', '/');
        }
        if (string.IsNullOrWhiteSpace(candidate))
        {
            return false;
        }
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string candidateAbsolute = candidate;
        if (!Path.IsPathRooted(candidateAbsolute))
        {
            candidateAbsolute = Path.GetFullPath(Path.Combine(projectRoot, candidateAbsolute));
        }
        else
        {
            candidateAbsolute = Path.GetFullPath(candidateAbsolute);
        }
        if (!Directory.Exists(candidateAbsolute))
        {
            return false;
        }
        string normalizedProjectRoot = projectRoot.Replace('\\', '/');
        string normalizedCandidateAbsolute = candidateAbsolute.Replace('\\', '/');
        if (!normalizedCandidateAbsolute.StartsWith(normalizedProjectRoot, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        string relative = normalizedCandidateAbsolute.Substring(normalizedProjectRoot.Length);
        if (relative.StartsWith("/"))
        {
            relative = relative.Substring(1);
        }
        relative = relative.Replace('\\', '/');
        if (string.IsNullOrEmpty(relative))
        {
            return false;
        }
        if (!relative.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase) && !relative.Equals("Assets", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        assetFolderPath = relative;
        absoluteFolderPath = normalizedCandidateAbsolute;
        return true;
    }

    private List<RenameEntry> CollectEntries(string assetFolderPath, string absoluteFolderPath)
    {
        string prefix = _currentPrefix ?? string.Empty;
        string backfix = _currentBackfix ?? string.Empty;
        string[] files = Directory.GetFiles(absoluteFolderPath);
        List<RenameEntry> result = new List<RenameEntry>();
        for (int i = 0; i < files.Length; i++)
        {
            string file = files[i];
            if (file.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            string fileName = Path.GetFileName(file);
            string baseName = Path.GetFileNameWithoutExtension(fileName);
            if (!string.IsNullOrEmpty(prefix) && !baseName.StartsWith(prefix, StringComparison.Ordinal))
            {
                continue;
            }
            if (!string.IsNullOrEmpty(backfix) && !baseName.EndsWith(backfix, StringComparison.Ordinal))
            {
                continue;
            }
            int start = prefix.Length;
            int end = baseName.Length - backfix.Length;
            if (end <= start)
            {
                continue;
            }
            string numericPart = baseName.Substring(start, end - start);
            if (!int.TryParse(numericPart, out int number))
            {
                continue;
            }
            string assetPath = $"{assetFolderPath}/{fileName}".Replace('\\', '/');
            string absolutePath = $"{absoluteFolderPath}/{fileName}".Replace('\\', '/');
            string extension = Path.GetExtension(fileName);
            result.Add(new RenameEntry
            {
                AssetPath = assetPath,
                AbsolutePath = absolutePath,
                Extension = extension,
                CurrentNumber = number
            });
        }
        result.Sort((a, b) => a.CurrentNumber.CompareTo(b.CurrentNumber));
        return result;
    }

    private void ConfigureTargets(List<RenameEntry> entries)
    {
        string prefix = _newPrefix ?? string.Empty;
        string backfix = _newBackfix ?? string.Empty;
        for (int i = 0; i < entries.Count; i++)
        {
            entries[i].FinalBaseName = $"{prefix}{i + 1}{backfix}";
        }
    }

    private bool ValidateTargets(List<RenameEntry> entries, string absoluteFolderPath)
    {
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < entries.Count; i++)
        {
            RenameEntry entry = entries[i];
            string finalFileName = $"{entry.FinalBaseName}{entry.Extension}";
            string finalAbsolutePath = $"{absoluteFolderPath}/{finalFileName}".Replace('\\', '/');
            if (!seen.Add(finalAbsolutePath))
            {
                _statusMessage = "Final file names collide.";
                _statusType = MessageType.Error;
                return false;
            }
            if (File.Exists(finalAbsolutePath) && !string.Equals(finalAbsolutePath, entry.AbsolutePath, StringComparison.OrdinalIgnoreCase))
            {
                _statusMessage = "A file already exists with the target name.";
                _statusType = MessageType.Error;
                return false;
            }
        }
        return true;
    }

    private bool RenameToTemporary(List<RenameEntry> entries, string assetFolderPath, string absoluteFolderPath)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            RenameEntry entry = entries[i];
            string tempBase = $"tmp_{Guid.NewGuid():N}";
            string error = AssetDatabase.RenameAsset(entry.AssetPath, tempBase);
            if (!string.IsNullOrEmpty(error))
            {
                _statusMessage = error;
                _statusType = MessageType.Error;
                return false;
            }
            string tempFileName = $"{tempBase}{entry.Extension}";
            entry.AssetPath = $"{assetFolderPath}/{tempFileName}".Replace('\\', '/');
            entry.AbsolutePath = $"{absoluteFolderPath}/{tempFileName}".Replace('\\', '/');
        }
        AssetDatabase.Refresh();
        return true;
    }

    private bool RenameToFinal(List<RenameEntry> entries)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            RenameEntry entry = entries[i];
            string error = AssetDatabase.RenameAsset(entry.AssetPath, entry.FinalBaseName);
            if (!string.IsNullOrEmpty(error))
            {
                _statusMessage = error;
                _statusType = MessageType.Error;
                return false;
            }
            string parent = Path.GetDirectoryName(entry.AssetPath) ?? string.Empty;
            parent = parent.Replace('\\', '/');
            string finalFileName = $"{entry.FinalBaseName}{entry.Extension}";
            entry.AssetPath = $"{parent}/{finalFileName}";
            string absoluteParent = Path.GetDirectoryName(entry.AbsolutePath) ?? string.Empty;
            absoluteParent = absoluteParent.Replace('\\', '/');
            entry.AbsolutePath = $"{absoluteParent}/{finalFileName}";
        }
        AssetDatabase.Refresh();
        return true;
    }

    private class RenameEntry
    {
        public string AssetPath;
        public string AbsolutePath;
        public string Extension;
        public int CurrentNumber;
        public string FinalBaseName;
    }
}
#endif
