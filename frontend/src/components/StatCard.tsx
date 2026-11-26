type Props = {
    title: string;
    value: string | number;
    subtitle?: string;
    color?: string;
};

export default function StatCard({
                                     title,
                                     value,
                                     subtitle,
                                     color = "bg-blue-500",
                                 }: Props) {
    return (
        <div className="rounded-xl bg-white p-6 shadow">
            <div className={`mb-4 h-2 w-16 rounded-full ${color}`} />
            <p className="text-sm font-medium text-slate-500">{title}</p>
            <p className="mt-2 text-3xl font-bold text-slate-900">{value}</p>

            {subtitle && (
                <p className="mt-1 text-xs text-slate-500">{subtitle}</p>
            )}
        </div>
    );
}