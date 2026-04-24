using Microsoft.EntityFrameworkCore;

namespace Practice.Service.Repository;

//Create repository interface
public interface IRepository<T> where T : class
{
    List<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    void Delete(int id);
}


//Create generic repository pattern with unit of work
//This pattern provides a way to centralize data access logic for different entities, promoting code reuse and maintainability.
public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public List<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public T? GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity != null)
        {
            Delete(entity);
        }
    }

    public IQueryable<T> AsQueryable()
    {
        return _dbSet.AsQueryable();
    }

}

//create unit of work and interface
public interface IUnitOfWork
{
    Repository<Person> PersonRepository { get; }
    Repository<Order> OrderRepository { get; }
    void SaveChanges();
}


public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    private Repository<Person>? _personRepository;
    public Repository<Person> PersonRepository => _personRepository ??= new Repository<Person>(_context);

    private Repository<Order>? _orderRepository;
    public Repository<Order> OrderRepository => _orderRepository ??= new Repository<Order>(_context);

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}
