using System;

namespace VeterinaryClinic.Common
{
    public interface IEntity
    {
        Guid Id { get; set; }
    }
}