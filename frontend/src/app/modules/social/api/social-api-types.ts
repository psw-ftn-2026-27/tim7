import { PageResult } from '../../../shared/api/page-result';

export type BlogStatus = 'Draft' | 'Published' | 'Archived';

export type BlogVoteType = 'Upvote' | 'Downvote';

export type BlogCategory = 'Food' | 'Nightlife' | 'Culture' | 'Nature' | 'Accommodation';

export interface CommentDto {
  id: string;
  userId: string;
  text: string;
  createdAt: string;
  lastModifiedAt: string | null;
  userEmail: string | null;
}

export interface KeyPointLocationDto {
  latitude: number;
  longitude: number;
}

export interface BlogSectionDto {
  keyPointName: string;
  sentence: string | null;
  images: string[];
  location: KeyPointLocationDto | null;
}

export interface BlogDto {
  id: string;
  authorId: string;
  title: string;
  description: string;
  createdAt: string;
  images: string[];
  status: BlogStatus;
  lastModifiedAt: string | null;
  city: string | null;
  categories: BlogCategory[];
  comments: CommentDto[];
  score: number;
  myVote: BlogVoteType | null;
  tourId: string | null;
  sections: BlogSectionDto[];
}

export interface CreateBlogDto {
  title: string;
  description: string;
  city: string | null;
  categories: BlogCategory[] | null;
}

export interface EditBlogDto {
  title: string;
  description: string | null;
  keptImages: string[] | null;
  city: string | null;
  categories: BlogCategory[] | null;
}

export interface BlogFilterDto {
  category: BlogCategory | null;
}

export type BlogListSection = 'Followed' | 'Club' | 'Local' | 'Other';

export interface BlogListItemDto {
  blog: BlogDto;
  section: BlogListSection;
  clubName: string | null;
}

export interface CreateCommentDto {
  text: string;
}

export interface UpdateCommentDto {
  text: string;
}

export interface VoteDto {
  type: BlogVoteType;
}

export type PreparedTourBlogStatus = 'Waiting' | 'Published';

export interface TourBlogSectionDto {
  keyPointId: string;
  keyPointName: string;
  location: KeyPointLocationDto;
  sentence: string | null;
  images: string[];
}

export interface PreparedTourBlogDto {
  tourExecutionId: string;
  tourId: string;
  authorId: string;
  title: string;
  status: PreparedTourBlogStatus;
  unassignedImages: string[];
  sections: TourBlogSectionDto[];
}

export interface WaitingTourBlogDto {
  tourExecutionId: string;
  tourName: string;
  completedAt: string;
}

export interface RenameTourBlogDto {
  title: string;
}

export interface PlaceImageDto {
  address: string;
  keyPointId: string;
  position: number;
}

export interface UnplaceImageDto {
  address: string;
}

export interface WriteSentenceDto {
  sentence: string | null;
}

export type ClubStatus = 'Active' | 'Closed';

export interface ClubDto {
  id: string;
  ownerId: string;
  name: string;
  description: string;
  images: string[];
  status: ClubStatus;
}

export interface CreateClubDto {
  name: string;
  description: string;
  images: string[] | null;
}

export interface UpdateClubDto {
  name: string;
  description: string;
  images: string[] | null;
}

export type ClubRole = 'Owner' | 'Moderator' | 'Member';

export type MembershipState = 'Member' | 'Pending' | 'None';

export interface ClubMemberDto {
  userId: string;
  role: ClubRole;
}

export interface ClubMembershipDto {
  id: string;
  ownerId: string;
  name: string;
  description: string;
  images: string[];
  status: ClubStatus;
  members: ClubMemberDto[];
  myState: MembershipState;
  myRole: ClubRole | null;
  pendingRequests: string[] | null;
  sentInvitations: ClubInvitationDto[] | null;
}

export interface ClubInvitationDto {
  userId: string;
  userEmail: string | null;
}

export interface ExplorerDto {
  id: string;
  email: string;
}

export interface MyInvitationDto {
  clubId: string;
  clubName: string;
}

export interface ChatMessageDto {
  id: string;
  authorId: string;
  authorEmail: string | null;
  text: string;
  sentAt: string;
  authorCanBeMuted: boolean;
}

export interface ChatMutedUserDto {
  userId: string;
  email: string | null;
}

export interface ClubChatDto {
  messages: PageResult<ChatMessageDto>;
  isPrivileged: boolean;
  isMuted: boolean;
  isLocked: boolean;
  mutedUsers: ChatMutedUserDto[];
}

export interface SendMessageDto {
  text: string;
}

export interface ConversationDto {
  id: string;
  otherUserId: string;
  otherUserEmail: string | null;
  lastMessageAt: string | null;
}

export interface FollowedUserDto {
  id: string;
  email: string;
}

export interface ConversationChatDto {
  otherUserId: string;
  otherUserEmail: string | null;
  messages: PageResult<ChatMessageDto>;
}

export interface StartConversationDto {
  otherUserId: string;
}

export type ClubOutingStatus = 'Scheduled' | 'Cancelled';

export interface ClubOutingDto {
  id: string;
  tourId: string;
  tourName: string;
  departureAt: string;
  status: ClubOutingStatus;
  registrationCount: number;
  isRegistered: boolean;
}

export interface OutingRegistrantDto {
  userId: string;
  email: string | null;
  registeredAt: string;
}

export interface ClubOutingDetailsDto {
  id: string;
  clubId: string;
  tourId: string;
  tourName: string;
  departureAt: string;
  status: ClubOutingStatus;
  registrationCount: number;
  isRegistered: boolean;
  hasTour: boolean;
  registrants: OutingRegistrantDto[];
}

export interface PublishedTourDto {
  tourId: string;
  name: string;
}

export interface ScheduleOutingDto {
  tourId: string;
  departureAt: string;
}
