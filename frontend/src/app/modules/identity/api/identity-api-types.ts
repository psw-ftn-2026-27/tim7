export type RelationshipStatus = 'None' | 'Pending' | 'Following';

export type FollowRequestStatus = 'Pending' | 'Accepted' | 'Rejected';

export interface FoundUserDto {
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  status: RelationshipStatus;
}

export interface UserDto {
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  isMutual: boolean;
}

export interface FollowCountsDto {
  followers: number;
  following: number;
}

export interface FollowRequestDto {
  userId: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  status: FollowRequestStatus;
}

export interface FollowRequestsDto {
  received: FollowRequestDto[];
  sent: FollowRequestDto[];
}

export interface ProfileDto {
  email: string;
  firstName: string | null;
  lastName: string | null;
  birthDate: string | null;
  city: string | null;
}

export interface UpdateProfileDto {
  firstName: string;
  lastName: string;
  birthDate: string | null;
  city: string;
}

export interface SuggestedUserDto {
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  mutualConnections: number;
}
