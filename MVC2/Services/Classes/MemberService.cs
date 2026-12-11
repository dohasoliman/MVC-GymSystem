using AutoMapper;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MemberViews;
using MVC2.ViewModels.PlanViews;

namespace MVC2.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository,IMembershipRepository membershipRepository,IMapper mapper, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;

            using var stream = createMember.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPhotos", ct);

            if (string.IsNullOrEmpty(photo)) return false;

            var member = _mapper.Map<Member>(createMember);
            member.Photo = photo;

            var result =  await _memberRepository.AddAsync(member) > 0;

            if(result == false)
            {
                _attachmentService.Delete(member.Photo, "MembersPhotos");
            }
            return result;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;

            if (await _membershipRepository.AnyAsync(M => M.MembersId == id && M.EndDate > DateTime.Now, ct)) return false;
            var result =  await _memberRepository.DeleteAsync(member,ct) > 0;
            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, "MembersPhotos");
            }
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemebersAsync(CancellationToken ct = default)
        {
           var members = await _memberRepository.GetAllAsync(ct);

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithCurrentMembership(id,DateTime.Now, ct);
            if (member is null) return null;

            var memberDetailsViewModel = _mapper.Map<MemberDetailsViewModel>(member);

            return memberDetailsViewModel;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id);
            if (member is null) return null;

            var memberViewModel = _mapper.Map<UpdateMemberViewModel>(member);

            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == updateMember.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct)) return false;

            _mapper.Map(updateMember, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

    }
}
