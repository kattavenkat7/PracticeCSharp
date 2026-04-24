using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Practice.Service;
using Practice.Service.Service;
using Practice.WebApi.ActionFilter;
namespace Practice.WebApi
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    //[ServiceFilter(typeof(LogAction))]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }


        [HttpGet]
        /// <summary>
        /// Gets all persons.
        /// </summary>
        /// <returns>A list of persons.</returns>
        public IActionResult Get()
        {
            var persons = _personService.GetPersons();
            return Ok(persons);
        }

        [HttpGet("{id}")]
        /// <summary>
        /// Gets a person by their ID.
        /// </summary>
        /// <param name="id">The ID of the person.</param>
        /// <returns>The person with the specified ID.</returns>
        public IActionResult Get(int id)
        {
            var person = _personService.GetPersonById(id);
            if (person is null)
            {
                return NotFound();
            }

            return Ok(person);
        }

        [HttpPost]
        /// <summary>
        /// Creates a new person.
        /// </summary>
        /// <param name="person">The person to create.</param>
        /// <returns>The created person.</returns>
        public IActionResult Post([FromBody] Person person)
        {
            var createdPerson = _personService.CreatePerson(person);
            return CreatedAtAction(nameof(Get), new { id = createdPerson.Id }, createdPerson);
        }

        [HttpPut("{id}")]
        /// <summary>
        /// Updates an existing person.
        /// </summary>
        /// <param name="id">The ID of the person to update.</param>
        /// <param name="person">The updated person data.</param>
        /// <returns>No content if successful, otherwise an error response.</returns>
        public IActionResult Put(int id, [FromBody] Person person)
        {
            if (id != person.Id)
            {
                return BadRequest("Route id and payload id do not match.");
            }

            var existingPerson = _personService.GetPersonById(id);
            if (existingPerson is null)
            {
                return NotFound();
            }

            _personService.UpdatePerson(person);
            return NoContent();
        }

        [HttpDelete("{id}")]
        /// <summary>
        /// Deletes a person by their ID.
        /// </summary>
        /// <param name="id">The ID of the person to delete.</param>
        /// <returns>No content if successful, otherwise an error response.</returns>

        public IActionResult Delete(int id)
        {
            var existingPerson = _personService.GetPersonById(id);
            if (existingPerson is null)
            {
                return NotFound();
            }

            _personService.DeletePerson(id);
            return NoContent();
        }

        ///
        /// GetOrdersByPersonId
        /// </summary>
        /// <param name="personId">The ID of the person.</param>
        /// <returns>The person with their orders.</returns>
        [HttpGet("{personId}/orders")]
        public IActionResult GetOrdersByPersonId(int personId)
        {
            var person = _personService.GetOrdersByPersonId(personId);
            if (person is null)
            {
                return NotFound();
            }

            return Ok(person);
        }
    }
}
