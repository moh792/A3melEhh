using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using A3melEhh.Data;
using A3melEhh.Models;
using System.Data;
using A3melEhh.DTOs;

namespace A3melEhh.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class events_controller : ControllerBase
    {
        private readonly A3mlEhhDbContext _context;

        public events_controller(A3mlEhhDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event_responseDTO>>> GetAllEvents()
        {
            return await _context.Events.Include(e => e.Tasks).Select(e => new Event_responseDTO
            {
                Id = e.ID,
                Title = e.Title,
                Description = e.Description,
                TimeOfEvent = e.TimeOfEvent,
                IsImportant = e.IsImportant,
                IsAttended = e.IsAttended,
                Tasks = e.Tasks != null ? e.Tasks.Select(t => new task_to_be_done_responseDTO
                {
                    Id = t.ID,
                    Title = t.Title,
                    whatToDO = t.WhatToDo,
                    IsCompleted = t.IsCompleted
                }).ToList() : new List<task_to_be_done_responseDTO>()
            }).ToListAsync();
        }

        [HttpGet("{name}")]
        public async Task<ActionResult<IEnumerable<Event_responseDTO>>> GetEventByname(string name)
        {
            var evnt= await _context.Events.Include(e => e.Tasks).Where(e => string.Equals(e.Title,name)).ToListAsync();
            
            if (evnt == null)
            {
                return NotFound();
            }
            List<Event_responseDTO> eventResponses = evnt.Select(e => new Event_responseDTO
            {
                Id = e.ID,
                Title = e.Title,
                Description = e.Description,
                TimeOfEvent = e.TimeOfEvent,
                IsImportant = e.IsImportant,
                IsAttended = e.IsAttended,
                Tasks = e.Tasks != null ? e.Tasks.Select(t => new task_to_be_done_responseDTO
                {
                    Id = t.ID,
                    Title = t.Title,
                    whatToDO = t.WhatToDo,
                    IsCompleted = t.IsCompleted
                }).ToList() : new List<task_to_be_done_responseDTO>()
            }).ToList();

            return eventResponses;
        }
        [HttpPost]
        public async Task<ActionResult<Event_responseDTO>> createEvent(create_EventDTo createdEvent)
        {
            var newEvent = new Events
            {
                Title = createdEvent.Title,
                Description = createdEvent.Description,
                TimeOfEvent = createdEvent.TimeOfEvent,
                IsImportant = createdEvent.IsImportant
            };
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return Created();
        }

            [HttpPut("(id)")]
    public async Task<IActionResult> editeEvent(int id , create_EventDTo updatedEvent)
        {
            var evnt_to_edit = await _context.Events.FindAsync(id);
            if (evnt_to_edit == null)
            {
                return NotFound();
            }
            if(updatedEvent.Title != null){evnt_to_edit.Title = updatedEvent.Title;}
            if(updatedEvent.Description != null){evnt_to_edit.Description = updatedEvent.Description;}
            evnt_to_edit.IsImportant = updatedEvent.IsImportant;
            evnt_to_edit.IsAttended = updatedEvent.IsAttended;
            await _context.SaveChangesAsync();
            return Ok();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> removeEvent(int id)
        {
            var evnt= await _context.Events.FindAsync(id) ;
            if (evnt == null)
            {
                return NotFound();
            }
            _context.Events.Remove(evnt);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

}
