import { PageResult } from '../../../shared/api/page-result';

export type TourDifficulty = 'Easy' | 'Moderate' | 'Hard';

export type TourStatus = 'Draft' | 'Published' | 'Archived';

export type TransportMode = 'Walking' | 'Bicycle' | 'Car';

export type TourSort =
  'DifficultyAscending' | 'DifficultyDescending' | 'PriceAscending' | 'PriceDescending';

export interface TransportTimeDto {
  transport: TransportMode;
  minutes: number;
}

export interface RecommendedGroupSizeDto {
  from: number;
  to: number;
}

export interface TourLengthDto {
  kilometers: number;
}

export interface TourDto {
  id: string;
  authorId: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  status: TourStatus;
  publishedAt: string | null;
  archivedAt: string | null;
  recommendedGroupSize: RecommendedGroupSizeDto;
  length: TourLengthDto | null;
  transportTimes: TransportTimeDto[];
  isFree: boolean | null;
  amount: number | null;
}

export interface CreateTourDto {
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  recommendedGroupSize: RecommendedGroupSizeDto;
}

export interface LocationDto {
  latitude: number;
  longitude: number;
}

export interface KeyPointDto {
  id: string;
  order: number;
  name: string;
  description: string;
  image: string;
  location: LocationDto;
  secret: string | null;
  isPublic: boolean;
}

export interface AuthorTourDto {
  id: string;
  authorId: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  status: TourStatus;
  publishedAt: string | null;
  archivedAt: string | null;
  recommendedGroupSize: RecommendedGroupSizeDto;
  length: TourLengthDto | null;
  transportTimes: TransportTimeDto[];
  keyPoints: KeyPointDto[];
}

export interface SaveKeyPointDto {
  name: string;
  description: string;
  location: LocationDto;
  secret: string | null;
  isPublic: boolean;
}

export interface PublicKeyPointDto {
  id: string;
  name: string;
  description: string;
  image: string;
  location: LocationDto;
}

export interface PublishedTourDto {
  id: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  length: TourLengthDto | null;
  transportTimes: TransportTimeDto[];
  keyPoints: PublicKeyPointDto[];
  isFree: boolean;
  hasNarration: boolean;
}

export interface TourPriceDto {
  isFree: boolean | null;
  amount: number | null;
}

export interface TourPreferenceDto {
  difficulties: TourDifficulty[];
  preferredTransportMode: TransportMode | null;
  tags: string[];
  applyPreferencesAutomatically: boolean;
}

export interface MyTourPreferencesDto {
  preferences: TourPreferenceDto | null;
}

export interface SaveTourPreferenceDto {
  difficulties: TourDifficulty[];
  preferredTransportMode: TransportMode | null;
  tags: string[];
}

export interface TourSearchDto {
  name: string | null;
  difficulties: TourDifficulty[] | null;
  tags: string[] | null;
  transport: TransportMode | null;
  minPrice: number | null;
  maxPrice: number | null;
  minLength: number | null;
  maxLength: number | null;
  sortBy: TourSort | null;
}

export interface TourOnMapDto {
  tour: TourDto;
  firstPublicKeyPointLocation: LocationDto | null;
}

export interface RecordLocationSearchDto {
  center: LocationDto;
  radiusKilometers: number;
  name: string | null;
  difficulties: TourDifficulty[] | null;
  tags: string[] | null;
  transport: TransportMode | null;
  minPrice: number | null;
  maxPrice: number | null;
  minLength: number | null;
  maxLength: number | null;
  resultCount: number;
}

export interface StartTourDto {
  tourId: string;
  startLocation: LocationDto;
  postcardId: string | null;
}

export interface TourExecutionKeyPointDto {
  id: string;
  name: string;
  description: string;
  image: string;
  location: LocationDto;
}

export interface CompletedKeyPointDto {
  id: string;
  order: number;
  name: string;
  description: string;
  completedAt: string;
  secret: string | null;
}

export interface ActiveTourExecutionDto {
  id: string;
  tourId: string;
  tourName: string;
  lastKnownLocation: LocationDto;
  completedKeyPoints: CompletedKeyPointDto[];
  nextKeyPoint: TourExecutionKeyPointDto | null;
  hasNarration: boolean;
  recordedKeyPointIds: string[];
}

export interface MyActiveTourExecutionDto {
  execution: ActiveTourExecutionDto | null;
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

export interface TourChatDto {
  messages: PageResult<ChatMessageDto>;
  isPrivileged: boolean;
  isMuted: boolean;
  isLocked: boolean;
  mutedUsers: ChatMutedUserDto[];
}

export interface SendMessageDto {
  text: string;
}

export interface DiscoveredSecretDto {
  keyPointId: string;
  name: string;
  secret: string | null;
  completedAt: string;
}

export type UnmetReviewCondition =
  'TourNotPurchased' | 'NotEnoughKeyPointsCompleted' | 'LastActivityTooLongAgo';

export interface ReviewDto {
  id: string;
  rating: number;
  comment: string;
  images: string[];
  createdAt: string;
  updatedAt: string;
  completionPercentage: number;
}

export interface MyReviewDto {
  review: ReviewDto | null;
  unmetCondition: UnmetReviewCondition | null;
}

export interface SaveReviewDto {
  rating: number;
  comment: string;
}

export type ReviewSortCriterion = 'Date' | 'Rating';

export type ReviewSortDirection = 'Ascending' | 'Descending';

export interface RatingCountDto {
  rating: number;
  count: number;
}

export interface TourReviewDto {
  id: string;
  touristId: string;
  authorName: string | null;
  rating: number;
  comment: string;
  images: string[];
  createdAt: string;
}

export interface TourReviewsDto {
  averageRating: number | null;
  totalCount: number;
  ratingCounts: RatingCountDto[];
  reviews: TourReviewDto[];
}

export type NarrationSpeed = 'Slow' | 'Normal' | 'Fast';

export type RecordingState = 'Current' | 'Outdated' | 'Missing';

export interface VoiceSettingsDto {
  voice: string;
  speed: NarrationSpeed;
}

export interface KeyPointRecordingDto {
  keyPointId: string;
  state: RecordingState;
  descriptionTooLong: boolean;
}

export interface NarrationDto {
  isEnabled: boolean;
  voiceSettings: VoiceSettingsDto | null;
  keyPoints: KeyPointRecordingDto[];
}

export interface AudioGenerationDto {
  isCompleted: boolean;
}

export interface PostcardDraftDto {
  keyPointName: string;
  image: string;
  location: LocationDto;
  story: string;
  excerpt: string;
}

export interface CreatePostcardDto {
  excerpt: string | null;
  message: string | null;
}

export interface PostcardDto {
  keyPointName: string;
  image: string;
  location: LocationDto;
  excerpt: string;
  message: string | null;
  tourId: string | null;
}

export interface MyPostcardDto {
  id: string;
  keyPointName: string;
  image: string;
  isOpened: boolean;
}

export interface KeyPointPostcardsDto {
  keyPointName: string;
  postcardCount: number;
}

export interface WeeklyPostcardsDto {
  start: string;
  end: string;
  postcardCount: number;
}

export interface PostcardStatisticsDto {
  postcardCount: number;
  openedShare: number | null;
  averageTimeToOpeningInSeconds: number | null;
  startedExecutionCount: number;
  topKeyPoints: KeyPointPostcardsDto[];
  weeklyPostcards: WeeklyPostcardsDto[];
}

export type TourExecutionStatus = 'Active' | 'Abandoned' | 'Completed';

export interface TourExecutionSummaryDto {
  id: string;
  tourName: string;
  status: TourExecutionStatus;
  startedAt: string;
  durationInSeconds: number;
  completionPercentage: number;
  canBeResumed: boolean;
}

export interface WalkedPeriodDto {
  path: LocationDto[];
}

export interface ExecutionKeyPointDto {
  id: string;
  name: string;
  location: LocationDto;
  completedAt: string | null;
  isMissed: boolean;
}

export interface TourExecutionDetailsDto {
  id: string;
  tourId: string;
  tourName: string;
  isTourPublished: boolean;
  walkedPeriods: WalkedPeriodDto[];
  keyPoints: ExecutionKeyPointDto[];
  missedHiddenKeyPointCount: number;
  durationInSeconds: number;
  distanceInKilometers: number;
}

export interface TourExecutionStatisticsDto {
  completedCount: number;
  abandonedCount: number;
  completionPercentage: number | null;
  totalDistanceInKilometers: number;
  averageDurationInSeconds: number | null;
  favoriteTags: string[];
}
