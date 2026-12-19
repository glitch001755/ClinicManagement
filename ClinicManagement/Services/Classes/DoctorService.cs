using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> DoctorRepository, IMapper mapper)
        {
            _doctorRepository = DoctorRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email, ct))
                throw new ConflictException($"A doctor with email '{dto.Email}' already exists.");

            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone, ct))
                throw new ConflictException($"A doctor with phone '{dto.Phone}' already exists.");

            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email && d.Id != id, ct))
                throw new ConflictException($"A doctor with email '{dto.Email}' already exists.");

            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone && d.Id != id, ct))
                throw new ConflictException($"A doctor with phone '{dto.Phone}' already exists.");

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            await _doctorRepository.DeleteAsync(doctor, ct);
            return true;
        }

    }
}
