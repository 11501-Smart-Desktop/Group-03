using System.Collections.Generic;

namespace SmartDesktopApp.Features.Group3
{
    /// <summary>
    /// 第 3 組資料存取介面契約（負責隔離 JSON 讀寫與商業邏輯）
    /// </summary>
    public interface IDataHandler
    {
        /// <summary>
        /// 讀取任務分類清單
        /// </summary>
        /// <returns>任務分類集合</returns>
        List<TaskCategory> LoadCategories();

        /// <summary>
        /// 讀取待辦事項清單
        /// </summary>
        /// <returns>待辦事項集合</returns>
        List<TodoItem> LoadTodos();

        /// <summary>
        /// 儲存待辦事項清單至本機檔案
        /// </summary>
        /// <param name="items">欲儲存的待辦事項集合</param>
        /// <returns>儲存成功回傳 true，失敗回傳 false</returns>
        bool SaveTodos(List<TodoItem> items);
    }
}