using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using A3melEhh.Data;
using A3melEhh.Models;
using A3melEhh.DTOs;

namespace A3melEhh.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class task_controller : ControllerBase
    {
        private readonly A3mlEhhDbContext _context;
        public task_controller(A3mlEhhDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<task_to_be_done_responseDTO>>> GetAllTasks()
        {
            if (_context.task_to_be_done == null)
            {
                return NotFound();
            }
            
            return await _context.task_to_be_done.Include(t => t.Event).Select(t => new task_to_be_done_responseDTO
            {
                Id = t.ID,
                Title = t.Title,
                whatToDO = t.WhatToDo,
                StartDate = t.StartDate,
                DeadLine = t.DeadLine,
                IsCompleted = t.IsCompleted,
                EventName = t.Event !=null ? t.Event.Title : "general task"
            }).ToListAsync();
        }
        [HttpGet("{deadline}")]
        public async Task<ActionResult<IEnumerable<task_to_be_done_responseDTO>>> GetTask(DateTime deadline)
        {
            if (_context.task_to_be_done == null)
            {
                return NotFound();
            }
            var task = await _context.task_to_be_done.Include(t => t.Event).Where(t => t.DeadLine == deadline).ToListAsync();
            if (task == null)
            {
                return NotFound();
            }
            List<task_to_be_done_responseDTO> taskDTO = new List<task_to_be_done_responseDTO>();
            foreach (var t in task)
            {
                taskDTO.Add(new task_to_be_done_responseDTO
                {
                    Id = t.ID,
                    Title = t.Title,
                    whatToDO = t.WhatToDo,
                    StartDate = t.StartDate,
                    DeadLine = t.DeadLine,
                    IsCompleted = t.IsCompleted,
                    EventName = t.Event != null ? t.Event.Title : "general task"
                });
            }
            return taskDTO;
        }

        [HttpPost]
        public async Task<ActionResult<task_to_be_done_responseDTO>> CreateTask(create_task_to_be_doneDTo task)
        {
            var newTask = new task_to_be_done
            {
                Title = task.Title,
                WhatToDo = task.whatToDO,
                StartDate = task.StartDate,
                DeadLine = task.DeadLine,
                IsCompleted = task.IsCompleted,
                EventID=task.EventID
            };
            _context.task_to_be_done.Add(newTask);
            await _context.SaveChangesAsync();

            var taskResponse = new task_to_be_done_responseDTO
            {
                Id = newTask.ID,
                Title = newTask.Title,
                whatToDO = newTask.WhatToDo,
                StartDate = newTask.StartDate,
                DeadLine = newTask.DeadLine,
                IsCompleted = newTask.IsCompleted,
                EventName = newTask.Event != null ? newTask.Event.Title : "general task"
            };
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, create_task_to_be_doneDTo task)
        {
            var task_to_update = await _context.task_to_be_done.FindAsync(id);
            if (task_to_update == null)
            {
                return NotFound();
            }
            if(task.Title != null){task_to_update.Title = task.Title;}
            if(task.whatToDO != null){task_to_update.WhatToDo = task.whatToDO;}
            if(task.DeadLine != null){task_to_update.DeadLine = task.DeadLine;}
            if( task.IsCompleted == false ){task_to_update.IsCompleted = task.IsCompleted;}
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deletEvent = await _context.task_to_be_done.FindAsync(id);
            if (deletEvent == null)
            {
                return NotFound();
            }
            _context.task_to_be_done.Remove(deletEvent);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}