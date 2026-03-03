using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace LSC.PersonalNotes.Application.Services
{
    public class UserClaims : IUserClaims
    {
        private readonly INoteAppService userProfileService;

        public UserClaims(IHttpContextAccessor httpContextAccessor, INoteAppService userProfileService)
        {
            HttpContextAccessor = httpContextAccessor;
            this.userProfileService = userProfileService;
        }

        public IHttpContextAccessor HttpContextAccessor { get; }

        public bool IsUserAuthenticated()
        {
            var identity = HttpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            return (identity != null && identity.IsAuthenticated);
        }
        private string GetClaimInfo(string property)
        {
            var propertyData = "";
            var identity = HttpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null && identity.IsAuthenticated)
            {
                IEnumerable<Claim> claims = identity.Claims;
                // or
                propertyData = identity.Claims.FirstOrDefault(d => d.Type.Contains(property))?.Value;

            }
            return propertyData;
        }


        public string GetAdObjectId()
        {
            return GetClaimInfo("objectidentifier");
        }
        //public List<string> GetUserRolesFromClaims()
        //{
        //    var roles = GetClaimInfo("extension_userRoles"); ;
        //    return string.IsNullOrEmpty(roles) ? new List<string>() : roles.Split(',').ToList();
        //}

        //public int GetUserIdFromClaims()
        //{
        //    var userId = GetClaimInfo("extension_userId");
        //    return Convert.ToInt32(userId);
        //}

        public string GetUserEmail()
        {
            var email = GetClaimInfo("preferred_username");
            return email;
        }

        public async Task<int> GetUserUserIdAsync() 
        {
            var email = GetClaimInfo("preferred_username");
            var emailFromClaims = string.IsNullOrEmpty(email) ? string.Empty : email;

            var userInfo = await userProfileService.GetUserProfileByEmailIdAsync(emailFromClaims);
            return userInfo==null?0:userInfo.UserId;
        }

        public string GetUserRole()
        {
            var email = GetClaimInfo("preferred_username");
            var role = email.Equals("learnsmartcoding@gmail.com") ? "Admin" : "User";
            return role;
        }
        public UserProfileDto GetUserInfo()
        {
            var userInfo = new UserProfileDto()
            {
                DisplayName = GetClaimInfo("name"),
                FirstName = GetClaimInfo("givenname"),
                LastName = GetClaimInfo("surname"),
                AdObjId = GetClaimInfo("objectidentifier"),
                Email = GetClaimInfo("preferred_username")
            };
            
            //userInfo.UserId= userinDb.us
            return userInfo;
        }
    }
}
