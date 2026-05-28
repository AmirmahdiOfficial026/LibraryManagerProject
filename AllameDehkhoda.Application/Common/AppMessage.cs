namespace AllameDehkhoda.Application.Common
{
    public class AppMessage
    {
        public static string NotUpdate = "لطفا یک فیلد را تغییر دهید.";
        public const string UnknowError = ". خطایی در عملیات رخ داده است";

        //bookMessage
        public const string BookNotFound = "! کتاب مورد نظر یافت نشد";
        public const string BookAdded = ". کتاب جدید با موفقیت اضافه شد";
        public const string BookDeleted = ". کتاب با موفقیت حذف شد";
        public const string BookAlreadyDeleted = ". این کتاب قبلا حذف شده است";
        public const string BookUnAlreadyDeleted = ". این کتاب قبلا حذف نشده است";
        public const string BookRestored = ". کتاب با موفقیت بازیابی شد";
        public const string BookUpdated = ". اطلاعات کتاب با موفقیت بروزرسانی شد";
        public const string BookHasBorrow = ". این کتاب به امانت سپرده شده است و امکان حذف آن وجود ندارد";
        public static string ISBNIsAvaile = "کتابی با این کد شابک در لیست وجود دارد . لطفا یک کد دیگر وارد کنید.";
        public static string ISBNNotTrue = "کدشابک باید بیش از 5 رقم باشد.";
        public static string TitleWasFarsi = "نام کتاب باید به فارسی باشد.";
        public static string DescriptionWasFarsi = "توضیحات کتاب باید به فارسی باشد.";
        public static string AutherWasFarsi = "نام نویسنده باید به فارسی باشد.";
        public static string BookWasRemoved = "کتابی با این شناسه قبلا حذف شده است";
        public static string BookWasRestored = "کتابی با این شناسه قبلا حذف نشده است";
        public static string BookRemoved = "کتاب با موفقیت حذف شد.";
        //memberMessage
        public const string MemberNotFound = "! کاربر موردنظر یافت نشد";
        public const string MemberAdded = ". کاربر جدید با موفقیت اضافه شد";
        public const string MemberDeleted = ". کاربر با موفقیت حذف شد";
        public const string MemberAlreadyDeleted = ". این کاربر قبلا حذف شده است";
        public const string MemberUnAlreadyDeleted = ". این کاربر قبلا حذف نشده است";
        public const string MemberRestored = ". کاربر با موفقیت بازیابی شد";
        public const string MemberUpdated = ". اطلاعات کاربر با موفقیت بروزرسانی شد";
        public const string MemberHasBorrow = ". این کاربر یک امانت ثبت شده دارد و امکان حذف آن وجود ندارد";
        public static string SSNIsAvaile = "کاربری با این کدملی در لیست وجود دارد.";
        public static string SSNNotTrue = "کدملی باید 10 رقم باشد.";
        public static string FirstnameWasFarsi = "نام کاربر باید به فارسی باشد.";
        public static string LastnameWasFarsi = "نام خانوادگی کاربر باید به فارسی باشد.";
        public static string PhoneNumberWasNumber = "شماره تماس باید 11 رقم باشد.";
        public static string RegesterDateNotTrue = "تاریخ ثبت نام را به درستی وارد کنید.";
        public static string MemberWasRemoved = "کاربری با این شناسه قبلا حذف شده است";
        public static string MemberWasRestored = "کاربری با این شناسه قبلا حذف نشده است";
        //BorrowMessage
        public const string BorrowAdded = ". امانت جدید با موفقیت ثبت شد";
        public const string BorrowDeleted = ". امانت با موفقیت حذف شد";
        public const string BookNotExistsForBorrow = "درحال حاضر نسخه ایی از این کتاب موجود نیست";
        public const string BorrowNotFound = "! امانت موردنظر یافت نشد";
        public const string BorrowIsReturned = ". امانت مورد نظر برگشت داده شد";
        public const string BorrowHasReturned = ". امانتی با این شناسه قبلا برگردانده شده";
        public const string MemberHaveBook = "کاربری با این کدملی قبلا کتابی با این کد شابک را به امانت برده و برنگردانده";
    }
}
