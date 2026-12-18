using System;

namespace SmartDesktopApp.Features.Group3
{
    /// <summary>
    /// 任務分類資料模型（組長制定之共用契約）
    /// </summary>
    public class TaskCategory
    {
        /// <summary>
        /// 分類唯一識別碼（例如：WORK, STUDY, LIFE）
        /// </summary>
        public string CategoryId { get; set; } = string.Empty;

        /// <summary>
        /// 分類顯示名稱的多語系 Key（必須加上 G3_ 前綴，例如：G3_CAT_WORK）
        /// </summary>
        public string NameKey { get; set; } = string.Empty;

        /// <summary>
        /// 下拉選單排序權重（數值越小越前面）
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }

    /// <summary>
    /// 待辦事項資料模型（組長制定之共用契約）
    /// </summary>
    public class TodoItem
    {
        /// <summary>
        /// 任務唯一識別碼（建議使用 Guid 字串）
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// 所屬分類識別碼（對應 TaskCategory.CategoryId）
        /// </summary>
        public string CategoryId { get; set; } = string.Empty;

        /// <summary>
        /// 任務標題內容
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 預計截止日期
        /// </summary>
        public DateTime DueDate { get; set; } = DateTime.Today;

        /// <summary>
        /// 是否已完成
        /// </summary>
        public bool IsCompleted { get; set; } = false;

        /// <summary>
        /// 任務建立時間
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 任務完成時間（未完成時為 null）
        /// </summary>
        public DateTime? CompletedAt { get; set; } = null;
    }
}
