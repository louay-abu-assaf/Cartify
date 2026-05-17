CREATE TABLE NotificationQueue (
    QueueID INT PRIMARY KEY IDENTITY(1,1),
    RecipientEmail NVARCHAR(255) NOT NULL,
    Subject NVARCHAR(255) NOT NULL,
    Body NVARCHAR(MAX) NOT NULL,
    
    -- حالة الرسالة: 0 (جاري الانتظار)، 1 (تم الإرسال بنجاح)، -1 (فشل الإرسال)
    Status INT DEFAULT 0, 
    
    -- لتسجيل وقت الإضافة ووقت الإرسال الفعلي
    CreatedAt DATETIME DEFAULT GETDATE(),
    ProcessedAt DATETIME NULL,
    
    -- لتخزين رسالة الخطأ في حال فشل الإرسال (مفيدة جداً للـ Debugging)
    ErrorMessage NVARCHAR(MAX) NULL
);