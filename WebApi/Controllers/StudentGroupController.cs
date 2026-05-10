using System;
using Domain.Models;
using Infrastucture.Services;
using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers;

[ApiController]
[Route("groups")]
public class StudentGroupController
{
        private StudentGroupService _studentGroup = new();
        [HttpGet]
        public async Task<List<StudentGroup>> GetStudentGroups()
        {
            return await _studentGroup.GetStudentGroupsAsync();
        }
        [HttpPost("{groupid:int}/students/{studentid:int}")]
        public async Task<bool> AddStudentGroup(StudentGroup studentGroup)
        {
            return await _studentGroup.AddStudentGroupAsync(studentGroup);
        }
        [HttpDelete("{id:int}")]
        public async Task<bool> DeleteStudentGroup(int id)
        {
            return await _studentGroup.DeleteStudentGroupAsync(id);
        }
}
