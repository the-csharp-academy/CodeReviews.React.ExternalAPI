interface SkeletonProps {
    ClassName?: string;
}

export function Skeleton({ ClassName = '' }: SkeletonProps){
    return (
        <div
            aria-hidden="true"
            className={`animate-pulse rounded-md bg-gray-200 ${ClassName}`}
        />
    )
}