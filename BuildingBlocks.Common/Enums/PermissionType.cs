using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.Common.Enums
{
    public enum PermissionType
    {
        CreateUser = 1,
        ReadUser = 2,
        UpdateUser = 3,
        DeactivateUser = 4,
        ActivateUser = 5,
        DeleteUser = 6,
        AssignRole = 7,
        RemoveRole = 8,
        ResetPassword = 9,
        CreateRole = 10,
        ReadRole = 11,
        UpdateRole = 12,
        DeleteRole = 13,
        AssignPermissions = 14,
        CreatePermissionGroup = 15,
        ReadPermissionGroup = 16,
        UpdatePermissionGroup = 17,
        DeletePermissionGroup = 18,
        CreatePermission = 19,
        ReadPermission = 20,
        UpdatePermission = 21,
        DeletePermission = 22,

        AccessDashboardTab = 23,
        AccessMyTasksTab = 24,
        AccessAssignedByMeTab = 25,
        AccessTeamBoardTab = 26,

        ViewTaskStatisticsAndKPIs = 27,
        ViewTeamPerformanceIndicators = 28,

        ViewTaskList = 29,
        ViewTaskDetails = 30,
        CreateTasks = 31,
        EditAssignedTasks = 32,
        EditAnyTask = 33,
        DeleteTasks = 34,
        UpdateTaskStatus = 35,
        MarkTasksAsCompleted = 36,
        ReopenCompletedTasks = 37,

        AssignTasks = 38,
        ReassignTasks = 39,

        AddTags = 40,
        EditTags = 41,
        RemoveTags = 42,

        ViewComments = 43,
        AddComments = 44,
        MentionUsers = 45,
        EditOwnComments = 46,
        DeleteComments = 47,

        ViewAttachments = 48,
        UploadAttachments = 49,
        DownloadAttachments = 50,
        DeleteAttachments = 51,

        ViewActivityHistory = 52,

        ViewTeamTasks = 53,
        MonitorTeamWorkload = 54,

        ViewAllTasksAcrossOrganization = 55,
        ManageTaskPermissions = 56,
        ManageTaskConfigurationSettings = 57,
    }
}