using LSC.PersonalNotes.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface IUserClaims
    {
        string GetUserEmail();
        Task<int> GetUserUserIdAsync();
        //int GetUserIdFromClaims();
        string GetAdObjectId();
        //List<string> GetUserRolesFromClaims();
        UserProfileDto GetUserInfo();
        bool IsUserAuthenticated();
        string GetUserRole();
    }
}
