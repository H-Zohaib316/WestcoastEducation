namespace WCEducation.Domain.Interfaces;





public interface IRepository<T>
{

    void Add(T enity);


    IEnumerable<T> GetAll();


    //Skriva ner  i listan till en txt
    void SaveToFile(string filePath);

    //Läsa in filen med exempelvis studenter
    IEnumerable<T> LoadFromFile(string filePath);
}