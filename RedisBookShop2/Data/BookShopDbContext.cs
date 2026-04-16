using Microsoft.EntityFrameworkCore;
using RedisBookShop2.Models;

namespace RedisBookShop2.Data;

public class BookShopDbContext : DbContext
{
    public BookShopDbContext(DbContextOptions<BookShopDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
    new Book { Id = 1, Title = "Кобзар", Author = "Тарас Шевченко", Genre = "Поезія", Price = 250, Year = 1840 },
    new Book { Id = 2, Title = "Тіні забутих предків", Author = "Михайло Коцюбинський", Genre = "Проза", Price = 180, Year = 1911 },
    new Book { Id = 3, Title = "Лісова пісня", Author = "Леся Українка", Genre = "Драма", Price = 200, Year = 1911 },
    new Book { Id = 4, Title = "Хіба ревуть воли, як ясла повні?", Author = "Панас Мирний", Genre = "Проза", Price = 220, Year = 1880 },
    new Book { Id = 5, Title = "Місто", Author = "Валер'ян Підмогильний", Genre = "Проза", Price = 190, Year = 1928 },
    new Book { Id = 6, Title = "Кайдашева сім'я", Author = "Іван Нечуй-Левицький", Genre = "Проза", Price = 170, Year = 1878 },
    new Book { Id = 7, Title = "Енеїда", Author = "Іван Котляревський", Genre = "Поезія", Price = 210, Year = 1798 },
    new Book { Id = 8, Title = "Intermezzo", Author = "Михайло Коцюбинський", Genre = "Проза", Price = 160, Year = 1908 },
    new Book { Id = 9, Title = "Захар Беркут", Author = "Іван Франко", Genre = "Проза", Price = 150, Year = 1883 },
    new Book { Id = 10, Title = "Чорна рада", Author = "Пантелеймон Куліш", Genre = "Проза", Price = 185, Year = 1857 },
    new Book { Id = 11, Title = "Маруся Чурай", Author = "Ліна Костенко", Genre = "Поезія", Price = 300, Year = 1979 },
    new Book { Id = 12, Title = "Тигролови", Author = "Іван Багряний", Genre = "Пригоди", Price = 240, Year = 1944 },
    new Book { Id = 13, Title = "Сад Гетсиманський", Author = "Іван Багряний", Genre = "Проза", Price = 260, Year = 1950 },
    new Book { Id = 14, Title = "Я (Романтика)", Author = "Микола Хвильовий", Genre = "Проза", Price = 140, Year = 1924 },
    new Book { Id = 15, Title = "Записки українського самашедшого", Author = "Ліна Костенко", Genre = "Проза", Price = 320, Year = 2010 },
    new Book { Id = 16, Title = "Ворошиловград", Author = "Сергій Жадан", Genre = "Проза", Price = 280, Year = 2010 },
    new Book { Id = 17, Title = "Інтернат", Author = "Сергій Жадан", Genre = "Проза", Price = 310, Year = 2017 },
    new Book { Id = 18, Title = "Музей покинутих секретів", Author = "Оксана Забужко", Genre = "Проза", Price = 450, Year = 2009 },
    new Book { Id = 19, Title = "Польові дослідження з українського сексу", Author = "Оксана Забужко", Genre = "Проза", Price = 210, Year = 1996 },
    new Book { Id = 20, Title = "Солодка Даруся", Author = "Марія Матіос", Genre = "Проза", Price = 230, Year = 2004 },
    new Book { Id = 21, Title = "Танго смерті", Author = "Юрій Винничук", Genre = "Проза", Price = 290, Year = 2012 },
    new Book { Id = 22, Title = "Фелікс Австрія", Author = "Софія Андрухович", Genre = "Проза", Price = 275, Year = 2014 },
    new Book { Id = 23, Title = "Тореадори з Васюківки", Author = "Всеволод Нестайко", Genre = "Дитяча", Price = 350, Year = 1973 },
    new Book { Id = 24, Title = "Маленький принц", Author = "Антуан де Сент-Екзюпері", Genre = "Казка", Price = 150, Year = 1943 },
    new Book { Id = 25, Title = "1984", Author = "Джордж Орвелл", Genre = "Антиутопія", Price = 220, Year = 1949 },
    new Book { Id = 26, Title = "Колгосп тварин", Author = "Джордж Орвелл", Genre = "Антиутопія", Price = 140, Year = 1945 },
    new Book { Id = 27, Title = "Великий Гетсбі", Author = "Френсіс Скотт Фіцджеральд", Genre = "Проза", Price = 195, Year = 1925 },
    new Book { Id = 28, Title = "Старий і море", Author = "Ернест Гемінґвей", Genre = "Проза", Price = 130, Year = 1952 },
    new Book { Id = 29, Title = "Три товариші", Author = "Еріх Марія Ремарк", Genre = "Проза", Price = 260, Year = 1936 },
    new Book { Id = 30, Title = "На Західному фронті без змін", Author = "Еріх Марія Ремарк", Genre = "Проза", Price = 240, Year = 1929 },
    new Book { Id = 31, Title = "Алхімік", Author = "Пауло Коельйо", Genre = "Філософія", Price = 180, Year = 1988 },
    new Book { Id = 32, Title = "Гаррі Поттер і філософський камінь", Author = "Дж. К. Ролінґ", Genre = "Фентезі", Price = 400, Year = 1997 },
    new Book { Id = 33, Title = "Володар перснів", Author = "Дж. Р. Р. Толкін", Genre = "Фентезі", Price = 600, Year = 1954 },
    new Book { Id = 34, Title = "Відьмак: Останнє бажання", Author = "Анджей Сапковський", Genre = "Фентезі", Price = 320, Year = 1993 },
    new Book { Id = 35, Title = "Дюна", Author = "Френк Герберт", Genre = "Фантастика", Price = 380, Year = 1965 },
    new Book { Id = 36, Title = "Марсіанин", Author = "Енді Вейр", Genre = "Фантастика", Price = 290, Year = 2011 },
    new Book { Id = 37, Title = "Квіти для Елджернона", Author = "Деніел Кіз", Genre = "Проза", Price = 210, Year = 1959 },
    new Book { Id = 38, Title = "Портрет Доріана Грея", Author = "Оскар Вайлд", Genre = "Проза", Price = 175, Year = 1890 },
    new Book { Id = 39, Title = "Майстер і Маргарита", Author = "Михайло Булгаков", Genre = "Містика", Price = 245, Year = 1967 },
    new Book { Id = 40, Title = "Шерлок Холмс", Author = "Артур Конан Дойл", Genre = "Детектив", Price = 310, Year = 1892 },
    new Book { Id = 41, Title = "Вбивство у Східному експресі", Author = "Агата Крісті", Genre = "Детектив", Price = 190, Year = 1934 },
    new Book { Id = 42, Title = "Код да Вінчі", Author = "Ден Браун", Genre = "Триллер", Price = 270, Year = 2003 },
    new Book { Id = 43, Title = "Дівчина з татуюванням дракона", Author = "Стіг Ларссон", Genre = "Детектив", Price = 330, Year = 2005 },
    new Book { Id = 44, Title = "Кульбабове вино", Author = "Рей Бредбері", Genre = "Проза", Price = 200, Year = 1957 },
    new Book { Id = 45, Title = "451 градус за Фаренгейтом", Author = "Рей Бредбері", Genre = "Антиутопія", Price = 185, Year = 1953 },
    new Book { Id = 46, Title = "Гра престолів", Author = "Джордж Р. Р. Мартін", Genre = "Фентезі", Price = 450, Year = 1996 },
    new Book { Id = 47, Title = "Атлант розправив плечі", Author = "Айн Ренд", Genre = "Філософія", Price = 550, Year = 1957 },
    new Book { Id = 48, Title = "Чоловік на ім'я Уве", Author = "Фредрік Бакман", Genre = "Проза", Price = 265, Year = 2012 },
    new Book { Id = 49, Title = "Sapiens: Людина розумна", Author = "Ювал Ной Харарі", Genre = "Наук-поп", Price = 420, Year = 2011 },
    new Book { Id = 50, Title = "Мистецтво війни", Author = "Сунь-дзи", Genre = "Філософія", Price = 150, Year = -500 }
);
    }
    
}