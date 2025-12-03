namespace AllameDehkhoda.Application.Common
{
    public class AppMessage
    {
        //bookMessage
        public const string BookNotFound = "! کتاب مورد نظر یافت نشد";
        public const string BookAdded = ". کتاب جدید با موفقیت اضافه شد";
        public const string BookDeleted = ". کتاب با موفقیت حذف شد";
        public const string BookAlreadyDeleted = ". این کتاب قبلا حذف شده است";
        public const string BookUnAlreadyDeleted = ". این کتاب قبلا حذف نشده است";
        public const string BookRestored = ". کتاب با موفقیت بازیابی شد";
        public const string BookUpdated = ". اطلاعات کتاب با موفقیت بروزرسانی شد";
        public const string BookHasBorrow = ". این کتاب به امانت سپرده شده است و امکان حذف آن وجود ندارد";
        public const string UnknowError = ". خطایی در عملیات رخ داده است";
        //memberMessage
        public const string MemberNotFound = "! کاربر موردنظر یافت نشد";
        public const string MemberAdded = ". کاربر جدید با موفقیت اضافه شد";
        public const string MemberDeleted = ". کاربر با موفقیت حذف شد";
        public const string MemberAlreadyDeleted = ". این کاربر قبلا حذف شده است";
        public const string MemberUnAlreadyDeleted = ". این کاربر قبلا حذف نشده است";
        public const string MemberRestored = ". کاربر با موفقیت بازیابی شد";
        public const string MemberUpdated = ". اطلاعات کاربر با موفقیت بروزرسانی شد";
        public const string MemberHasBorrow = ". این کاربر یک امانت ثبت شده دارد و امکان حذف آن وجود ندارد";
        //BorrowMessage
        public const string BorrowAdded = ". امانت جدید با موفقیت ثبت شد";
        public const string BorrowDeleted = ". امانت با موفقیت حذف شد";
        public const string BookNotExistsForBorrow = "درحال حاضر نسخه ایی از این کتاب موجود نیست";
        public const string BorrowNotFound = "! امانت موردنظر یافت نشد";
        public const string BorrowIsReturned = ". امانت مورد نظر برگشت داده شد";
    }
}
