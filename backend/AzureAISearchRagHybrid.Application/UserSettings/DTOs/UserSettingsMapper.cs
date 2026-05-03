using AzureAISearchRagHybrid.Core.Entities;
using Riok.Mapperly.Abstractions;

namespace AzureAISearchRagHybrid.Application.UserSettings.DTOs;

/// <summary>
/// Mapper generowany przez Mapperly konwertujący encję <see cref="UserSetting"/> na DTO.
/// </summary>
[Mapper]
public static partial class UserSettingsMapper
{
	[MapperIgnoreSource(nameof(UserSetting.CreatedAt))]
	[MapperIgnoreSource(nameof(UserSetting.CreatedBy))]
	[MapperIgnoreSource(nameof(UserSetting.ModifiedAt))]
	[MapperIgnoreSource(nameof(UserSetting.ModifiedBy))]
	[MapperIgnoreSource(nameof(UserSetting.User))]
	public static partial UserSettingsDto ToDto(this UserSetting entity);
}
