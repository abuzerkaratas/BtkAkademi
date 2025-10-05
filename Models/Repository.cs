using Microsoft.AspNetCore.Authentication;

namespace BtkAkademi.Models
{
    public static class Repository
    {
        // private static List<Candidate> applications = new List<Candidate>();
        private static List<Candidate> applications = new(); // yukarıda satırın alternatifi ve kısa yazımı. Bu satır sadece sınıf içinden erişilebilir, 
                                                             // Sadece Cadidate türünde nesneler içerebilir.
        public static IEnumerable<Candidate> Applications => applications;// sadce okunabilir, dışırıdan erişilebilir. IEnumerable<T>, C#’ta sıralanabilir (iterable) bir koleksiyon anlamına gelir.
                                                                          // Bu, koleksiyonun elemanlarına tek tek erişim sağlar, ancak koleksiyonun kendisini değiştirmez.
        public static void Add(Candidate candidate) //başvuru ekleme metodu
        {
            applications.Add(candidate);
        }
    }
}