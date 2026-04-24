using Microsoft.EntityFrameworkCore;
using Practice.Service.Repository;

namespace Practice.Service.Service;

public interface IPersonService
{
    List<Person> GetPersons();
    Person? GetPersonById(int id);
    Person CreatePerson(Person person);
    void UpdatePerson(Person person);
    void DeletePerson(int id);
    Person? GetOrdersByPersonId(int personId);

}
public class PersonService : IPersonService
{
    private readonly IUnitOfWork _unitOfWork;

    public PersonService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<Person> GetPersons()
    {
        return _unitOfWork.PersonRepository.GetAll().ToList();
    }

    public Person? GetPersonById(int id)
    {
        return _unitOfWork.PersonRepository.GetById(id);
    }

    public Person CreatePerson(Person person)
    {
        _unitOfWork.PersonRepository.Add(person);
        _unitOfWork.SaveChanges();
        return person;
    }

    public void UpdatePerson(Person person)
    {
        var dbperson = _unitOfWork.PersonRepository.GetById(person.Id);
        if (dbperson != null)
        {
            dbperson.Age= person.Age;
            dbperson.Name = person.Name;
            _unitOfWork.PersonRepository.Update(dbperson);
            _unitOfWork.SaveChanges();
        }
    }

    public void DeletePerson(int id)
    {
        _unitOfWork.PersonRepository.Delete(id);
        _unitOfWork.SaveChanges();
    }

    public Person? GetOrdersByPersonId(int personId)
    {
        return _unitOfWork.PersonRepository.AsQueryable()
            .Include(p => p.Orders)
            .FirstOrDefault(p => p.Id == personId);

    }

    public Person CreatePersonWithOrder(Person person, Order order)
    {
        _unitOfWork.OrderRepository.Add(order);
        person.Orders.Add(order);
        _unitOfWork.PersonRepository.Add(person);
        _unitOfWork.SaveChanges();

        return person;
    }
}
