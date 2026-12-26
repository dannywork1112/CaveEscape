using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>저장 파일 읽기·쓰기와 지형 압축. 무엇을 저장하는지는 모른다.</summary>
    public static class SaveService
    {
        const string FileName = "save.json", TempSuffix = ".tmp", BackupSuffix = ".bak";

        static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public static bool Exists => File.Exists(FilePath);

        /// <summary>임시 파일에 다 쓴 뒤 바꿔치기해서, 쓰는 도중 꺼져도 앞의 저장이 남는다.</summary>
        public static void Write(SaveData data)
        {
            try
            {
                string temp = FilePath + TempSuffix;
                File.WriteAllText(temp, JsonUtility.ToJson(data));
                if (Exists) File.Replace(temp, FilePath, FilePath + BackupSuffix);
                else File.Move(temp, FilePath);
            }
            catch (Exception e) { Debug.LogError($"저장하지 못했습니다: {e.Message}"); }
        }

        /// <summary>읽을 수 없거나 버전이 다르면 null.</summary>
        public static SaveData Read()
        {
            if (!Exists) return null;
            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                if (data != null && data.Version == SaveData.CurrentVersion) return data;
                Debug.LogWarning("저장 파일의 버전이 달라 쓰지 않습니다.");
            }
            catch (Exception e) { Debug.LogError($"저장 파일을 읽지 못했습니다: {e.Message}"); }
            return null;
        }

        public static void Delete()
        {
            if (Exists) File.Delete(FilePath);
        }

        public static string Pack(byte[] bytes)
        {
            using var memory = new MemoryStream();
            using (var zip = new GZipStream(memory, System.IO.Compression.CompressionLevel.Fastest, true)) zip.Write(bytes, 0, bytes.Length);
            return Convert.ToBase64String(memory.ToArray());
        }

        public static byte[] Unpack(string text)
        {
            using var zip = new GZipStream(new MemoryStream(Convert.FromBase64String(text)), CompressionMode.Decompress);
            using var memory = new MemoryStream();
            zip.CopyTo(memory);
            return memory.ToArray();
        }
    }
}
