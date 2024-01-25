// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using AutoMapper;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Mapping;

public class MappingProfile : Profile
{
  /// <inheritdoc />
  public MappingProfile()
  {
    CreateMap<ExportBufferItem, ExportDataRecord>()
      .ForMember(dest => dest.Identifier, opt => opt.MapFrom(src => src.Identifier))
      .ReverseMap();

    //CreateMap<ExportDataRecord, ExportBufferItem>()
    //  .ForMember(dest => dest.Identifier, opt => opt.MapFrom(src => src.Identifier));
  }
}
