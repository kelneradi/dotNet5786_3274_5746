namespace DalApi;
using DO;

public interface ICourier
{
    void Create(Courier item);
    Courier? Read(int id); 
    List<Courier> ReadAll(); 
    void Update(Courier item); 
    void Delete(int id); 
    void DeleteAll(); 
}
