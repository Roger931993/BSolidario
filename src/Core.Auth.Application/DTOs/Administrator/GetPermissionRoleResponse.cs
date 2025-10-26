using static Core.Auth.Domain.Enums.EnumTypes;

namespace Core.Auth.Application.DTOs.Administrator
{
    public class GetPermissionRoleResponse
    {
        public List<adm_permission_roleDto>? adm_permission_role { get; set; }
    }

    public class adm_permission_roleDto
    {
        public int? adm_permission_role_id { get; set; }
        public int? role_id { get; set; }
        public int? adm_permission_id { get; set; }
        public adm_permissionDto? adm_permission { get; set; }
    }

    public class adm_permissionDto
    {
        public int? adm_permission_id { get; set; }
        public int? adm_module_id { get; set; }
        public string? path { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public string? model { get; set; }
        public string? action { get; set; }
        public TypeService? type_service { get; set; }

        public adm_moduleDto? adm_module { get; set; }
        public List<adm_menu_itemDto>? adm_menu_item { get; set; }
        public List<adm_permission_roleDto>? adm_permission_role { get; set; }
    }

    public class adm_moduleDto
    {
        public int? adm_module_id { get; set; }
        public string? name { get; set; }
        public int? order { get; set; }

        public List<adm_permissionDto>? adm_permission { get; set; }
    }

    public class adm_menu_itemDto
    {
        public int? adm_menu_item_id { get; set; }
        public int? adm_permission_id { get; set; }
        public int? parent_id { get; set; }
        public string? label { get; set; }
        public bool? is_title { get; set; }
        public string? icon { get; set; }
        public int? order { get; set; }

        public adm_permissionDto? adm_permission { get; set; }

    }
}
