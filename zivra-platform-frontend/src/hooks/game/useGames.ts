import { useState, useEffect } from 'react';
import { GameService } from '@/services/game/GameService';
import { Game } from '@/models/Game';
import { getUserRole } from '@/services/auth/UserService';
import { useToast } from '@/hooks/use-toast';

export const useGames = () => {
    const [games, setGames] = useState<Game[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const { toast } = useToast();
    const userRole = getUserRole();
    const isAdmin = userRole === 'Administrator';
    const [showPending, setShowPending] = useState(isAdmin);

    const fetchGames = async () => {
        try {
            setLoading(true);
            const data = await GameService.fetchGames(isAdmin ? true : showPending);
            setGames(data);
            setError(null);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Failed to load games');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchGames();
    }, [showPending, isAdmin]);

    const handleApprove = async (gameId: number) => {
        const game = games.find((g) => g.id === gameId);
        try {
            await GameService.approveGame(gameId);
            toast({ title: 'Game approved', description: `${game?.name ?? 'Game'} has been approved.` });
            await fetchGames();
        } catch (err) {
            toast({ title: 'Approval failed', description: 'Failed to approve game. Please try again.', variant: 'destructive' });
            setError(err instanceof Error ? err.message : 'Failed to approve game');
        }
    };

    const handleReject = async (gameId: number) => {
        const game = games.find((g) => g.id === gameId);
        try {
            await GameService.rejectGame(gameId);
            toast({ title: 'Game rejected', description: `${game?.name ?? 'Game'} has been rejected.` });
            await fetchGames();
        } catch (err) {
            toast({ title: 'Rejection failed', description: 'Failed to reject game. Please try again.', variant: 'destructive' });
            setError(err instanceof Error ? err.message : 'Failed to reject game');
        }
    };

    return {
        games,
        loading,
        error,
        showPending,
        setShowPending,
        isAdmin,
        handleApprove,
        handleReject,
        refreshGames: fetchGames
    };
};
