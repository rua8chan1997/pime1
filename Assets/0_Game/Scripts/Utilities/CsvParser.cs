using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Game.Utilities
{
    public class CSVParser<T> where T : new()
    {
        private class ColumnInfor
        {
            public string[] Path { get; set; }
            public int ColumnIndex { get; set; }
            public PropertyInfo PropertyInfo { get; set; }
        }

        private List<ColumnInfor> _columnMap = new List<ColumnInfor>();
        private Dictionary<string, PropertyInfo> _propertyCache = new Dictionary<string, PropertyInfo>();

        public List<T> Parse(TextAsset csvFile)
        {
            if (csvFile == null)
            {
                Debug.LogError("CSV file is null");
                return new List<T>();
            }

            List<string[]> rows = ParseCsvRows(csvFile.text);
            if (rows == null || rows.Count == 0) return new List<T>();

            int headerRow = DetectHeaderRowCount(rows);
            if (headerRow <= 0) return new List<T>();

            List<string[]> headerRows = rows.GetRange(0, headerRow);
            List<string[]> dataRows = rows.Skip(headerRow).ToList();

            BuildColumnInfors(headerRows);
            List<T> data = ParseDataRows(dataRows);
            return data;
        }

        private List<string[]> ParseCsvRows(string csvText)
        {
            List<string[]> rows = new List<string[]>();
            List<string> currentRow = new List<string>();
            string currentCell = "";
            bool inQuotes = false;

            for (int i = 0; i < csvText.Length; i++)
            {
                char c = csvText[i];
                char nextChar = i < csvText.Length - 1 ? csvText[i + 1] : '\0';

                if (c == '"')
                {
                    if (inQuotes && nextChar == '"')
                    {
                        currentCell += '"';
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    currentRow.Add(currentCell.Trim());
                    currentCell = "";
                }
                else if ((c == '\n' || c == '\r') && !inQuotes)
                {
                    if (c == '\r' && nextChar == '\n')
                    {
                        i++;
                    }
                    if (currentRow.Count > 0 || !string.IsNullOrEmpty(currentCell))
                    {
                        currentRow.Add(currentCell.Trim());
                        rows.Add(currentRow.ToArray());
                        currentRow.Clear();
                        currentCell = "";
                    }
                }
                else
                {
                    currentCell += c;
                }
            }

            if (currentRow.Count > 0 || !string.IsNullOrEmpty(currentCell))
            {
                currentRow.Add(currentCell.Trim());
                rows.Add(currentRow.ToArray());
            }

            return rows;
        }

        private int DetectHeaderRowCount(List<string[]> rows)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (IsEmptyRow(rows[i]))
                {
                    return i;
                }

                if (IsDataRow(rows[i]))
                {
                    return i;
                }
            }

            return rows.Count;
        }

        private bool IsEmptyRow(string[] row)
        {
            return row.All(cell => string.IsNullOrWhiteSpace(cell));
        }

        private bool IsDataRow(string[] row)
        {
            foreach (string cell in row)
            {
                if (string.IsNullOrWhiteSpace(cell)) continue;

                if (int.TryParse(cell, out _) || float.TryParse(cell, out _))
                    return true;
            }

            return false;
        }

        private void BuildColumnInfors(List<string[]> headerRows)
        {
            _columnMap.Clear();
            int maxColumns = headerRows.Max(row => row.Length);

            List<string[]> pathMatrix = new List<string[]>();
            for (int col = 0; col < maxColumns; col++)
            {
                List<string> path = new List<string>();
                string prevCell = null;
                for (int row = 0; row < headerRows.Count; row++)
                {
                    if (col >= headerRows[row].Length)
                    {
                        continue;
                    }

                    string cell = headerRows[row][col]?.Trim();
                    if (string.IsNullOrEmpty(cell))
                    {
                        if(string.IsNullOrEmpty(prevCell)){
                            path.Add(pathMatrix[^1][row]?.Trim());
                        }
                        else{
                            break;
                        }
                    }
                    else
                    {
                        prevCell = cell;
                        path.Add(cell);
                    }
                }
                
                if (path.Count > 0)
                {
                    string[] finalPath = path.Where(p => !string.IsNullOrEmpty(p)).ToArray();
                    if (finalPath.Length > 0)
                    {
                        pathMatrix.Add(finalPath);
                    }
                }
            }

            for (int col = 0; col < pathMatrix.Count; col++)
            {
                string[] path = pathMatrix[col];
                PropertyInfo propertyInfo = FindPropertyByPath(path);
                if (propertyInfo != null)
                {
                    _columnMap.Add(new ColumnInfor
                    {
                        Path = path,
                        ColumnIndex = col,
                        PropertyInfo = propertyInfo
                    });
                }
            }
        }


        private PropertyInfo FindPropertyByPath(string[] path)
        {
            Type currentType = typeof(T);
            PropertyInfo propertyInfo = null;
            for (int i = 0; i < path.Length; i++)
            {
                string propertyName = path[i];
                propertyInfo = GetPropertyInfo(currentType, propertyName);
                if (propertyInfo == null)
                {
                    return null;
                }

                if (i < path.Length - 1)
                {
                    currentType = propertyInfo.PropertyType;
                }
            }

            return propertyInfo;
        }

        private PropertyInfo GetPropertyInfo(Type type, string propertyName)
        {
            string cachedKey = $"{type.FullName}.{propertyName}";
            if (_propertyCache.TryGetValue(cachedKey, out PropertyInfo cachedProperty))
            {
                return cachedProperty;
            }

            PropertyInfo newProperty = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (newProperty != null)
            {
                _propertyCache[cachedKey] = newProperty;
            }

            return newProperty;
         }

        private List<T> ParseDataRows(List<string[]> dataRows)
        {
            List<T> results = new List<T>();
            foreach (string[] row in dataRows)
            {
                if (IsEmptyRow(row)) continue;

                T instance = new T();
                foreach (ColumnInfor columnInfo in _columnMap)
                {
                    if (columnInfo.ColumnIndex >= row.Length) continue;

                    string cellValue = row[columnInfo.ColumnIndex]?.Trim();
                    SetPropertyValue(instance, columnInfo.Path, columnInfo.PropertyInfo, cellValue);
                }

                results.Add(instance);
            }

            return results;
        }


        private void SetPropertyValue(T instance, string[] path, PropertyInfo finalProperty, string value)
        {
            object currentObject = instance;
            for (int i = 0; i < path.Length - 1; i++)
            {
                string propertyName = path[i];
                PropertyInfo propertyInfo = GetPropertyInfo(currentObject.GetType(), propertyName);
                if (propertyInfo == null) return;

                object nestedObject = propertyInfo.GetValue(currentObject);
                if (nestedObject == null)
                {
                    nestedObject = Activator.CreateInstance(propertyInfo.PropertyType);
                    propertyInfo.SetValue(currentObject, nestedObject);
                }

                currentObject = nestedObject;
            }

            object convertedValue = ConvertValue(value, finalProperty.PropertyType);
            finalProperty.SetValue(currentObject, convertedValue);
        }

        private object ConvertValue(string value, Type targetType)
        {
            if (string.IsNullOrWhiteSpace(value)) return GetDefaultValue(targetType);

            if (targetType == typeof(string)) return value;

            if (targetType == typeof(int))
            {
                return int.TryParse(value, out int result) ? result : 0;
            }

            if (targetType == typeof(float))
            {
                return float.TryParse(value, out float result) ? result : 0f;
            }

            if (targetType == typeof(bool))
            {
                return bool.TryParse(value, out bool result) && result;
            }


            return GetDefaultValue(targetType);
        }

        private object GetDefaultValue(Type type)
        {
            if (type.IsValueType)
            {
                return Activator.CreateInstance(type);
            }
            return null;
        }
    }
}