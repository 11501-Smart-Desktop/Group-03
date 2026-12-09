using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace SmartDesktopApp.Core
{
    public static class LanguageManager
    {
        // 儲存當前語系的所有 Key-Value 對照
        private static Dictionary<string, string> _dictionary = new Dictionary<string, string>();

        // 用來存【顯示名稱】對應到【檔案代碼】的字典
        // 例如: "English" -> "en-US"
        public static Dictionary<string, string> AvailableLanguages = new Dictionary<string, string>();

        // 掃描 Core 資料夾內所有的語言定義檔 (只看 Core，避免各組污染語言選單)
        public static void ScanLanguages()
        {
            AvailableLanguages.Clear();
            string corePath = Path.Combine(Application.StartupPath, "Core");

            if (Directory.Exists(corePath))
            {
                string[] files = Directory.GetFiles(corePath, "*.json");
                foreach (string file in files)
                {
                    try
                    {
                        string langCode = Path.GetFileNameWithoutExtension(file);
                        string json = File.ReadAllText(file, Encoding.UTF8);
                        var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                        if (data != null && data.ContainsKey("LANG_NAME"))
                        {
                            string langName = data["LANG_NAME"];
                            if (!AvailableLanguages.ContainsKey(langName))
                            {
                                AvailableLanguages.Add(langName, langCode);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[LanguageManager] 掃描語言檔失敗 ({file}): {ex.Message}");
                    }
                }
            }
        }

        // 讀取指定語系的 JSON 檔案 (Core + Features 各組自動合併)
        public static void LoadLanguage(string langCode)
        {
            // 每次切換語系時重建字典，確保不殘留舊語言文字
            _dictionary = new Dictionary<string, string>();

            // 1. 先載入主核心語系 (例如 Core\zh-TW.json)
            string coreFilePath = Path.Combine(Application.StartupPath, "Core", $"{langCode}.json");
            LoadJsonIntoDictionary(coreFilePath);

            // 2. 再掃描 Features 底下各組資料夾內的語系檔 (支援 zh-TW.json 或 lang.zh-TW.json)
            string featuresPath = Path.Combine(Application.StartupPath, "Features");
            if (Directory.Exists(featuresPath))
            {
                string[] groupFiles = Directory.GetFiles(featuresPath, $"*{langCode}.json", SearchOption.AllDirectories);
                foreach (string file in groupFiles)
                {
                    LoadJsonIntoDictionary(file);
                }
            }
        }

        // 安全讀取單一 JSON 並合併至字典
        private static void LoadJsonIntoDictionary(string filePath)
        {
            if (!File.Exists(filePath)) return;

            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                if (data == null) return;

                foreach (var kv in data)
                {
                    if (!_dictionary.ContainsKey(kv.Key))
                    {
                        _dictionary[kv.Key] = kv.Value;
                    }
                    else
                    {
                        // 若有 Key 重複，保留先載入的（Core 優先），並在 Output 視窗發出警告
                        Debug.WriteLine($"[LanguageManager] 警告：語系 Key '{kv.Key}' 重複，已略過 ({filePath})");
                    }
                }
            }
            catch (Exception ex)
            {
                // 單一組別 JSON 語法寫錯時，不影響其他組與主程式執行
                Debug.WriteLine($"[LanguageManager] JSON 格式錯誤或讀取失敗 ({filePath}): {ex.Message}");
            }
        }

        // 根據 Key 取得文字的方法
        public static string GetString(string key)
        {
            if (!string.IsNullOrEmpty(key) && _dictionary != null && _dictionary.ContainsKey(key))
                return _dictionary[key];
            return key; // 如果找不到，就回傳 Key 當作警告
        }
    }
    public interface ITranslatable
    {
        void RefreshUI();
    }
}